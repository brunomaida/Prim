using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Prim.Buffers;

/// <summary>
/// Lock-free multi-producer/single-consumer ring for unmanaged types. Port of Relay v1.2.0
/// <c>MpscRingBuffer</c>. Producers claim positions with one CAS on the shared tail; the consumer reads a
/// per-slot published flag, so it delivers in claim order and waits at the first claimed but unflagged slot.
/// </summary>
/// <remarks>
/// <para>Layout: <c>_claimedTail</c>, <c>_headCache</c> and <c>_head</c> each sit on their own 128-byte
/// <see cref="PaddedLong"/>. Slot stride is <c>64 + sizeof(T)</c> rounded up to a multiple of 4: an <c>int</c> flag
/// at offset 0 (always 4-byte aligned, as ARM64 <c>ldar</c>/<c>stlr</c> require) and <c>T</c> at offset 64. Slots are
/// 64-byte aligned (flag and payload on separate cache lines) only when <c>sizeof(T)</c> is a multiple of 64.
/// Producers read <c>_head</c> only when the cached head says the ring looks full.</para>
/// <para>Contract: any number of producer threads, one consumer thread.</para>
/// </remarks>
/// <typeparam name="T">Unmanaged element type.</typeparam>
public sealed unsafe class MpscRing<T> : IDisposable where T : unmanaged
{
    private byte* _basePtr;              // null after Dispose: a use after Dispose faults at a null-page address
    private readonly int _stride;        // = 64 + sizeof(T) rounded up to 4, so every flag is 4-byte aligned
    private readonly nuint _bytesAllocated;
    private int _mask;                   // 0 after Dispose: every position maps to null + 0 (flag) or null + 64 (value)

    private PaddedLong _claimedTail;
    private PaddedLong _headCache;       // multi-writer; always Volatile so a 32-bit process cannot tear it (plain mov on x64)
    private PaddedLong _head;

    private bool _disposed;

    /// <summary>Number of slots in the ring.</summary>
    public int Capacity { get; }

    /// <summary>
    /// Claimed minus consumed positions (approximate, non-atomic); includes claimed slots not yet flagged.
    /// Any thread. May be transiently negative or stale off the consumer thread.
    /// </summary>
    public int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (int)(Volatile.Read(ref _claimedTail.Value) - Volatile.Read(ref _head.Value));
    }

    /// <summary>True when every slot is claimed (approximate under contention). Producer side.</summary>
    public bool IsFull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Volatile.Read(ref _claimedTail.Value) - Volatile.Read(ref _head.Value) >= Capacity;
    }

    /// <summary>
    /// True when the head slot's flag is clear. Consumer thread only. A claimed but not yet flagged head slot
    /// reads as empty, so <see cref="IsEmpty"/> can be true while <see cref="Count"/> is positive.
    /// </summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Volatile.Read(ref PublishedAt(_head.Value)) == 0;
    }

    /// <param name="capacity">Must be a positive power of two.</param>
    /// <exception cref="ArgumentException"><paramref name="capacity"/> is not a positive power of two.</exception>
    /// <exception cref="OverflowException"><c>capacity * stride</c> overflows <see cref="nuint"/> (32-bit process only).</exception>
    public MpscRing(int capacity)
    {
        if (capacity <= 0 || (capacity & (capacity - 1)) != 0)
            throw new ArgumentException("Capacity must be a positive power of two.", nameof(capacity));

        Capacity        = capacity;
        _mask           = capacity - 1;
        _stride         = 64 + ((sizeof(T) + 3) & ~3);
        _bytesAllocated = checked((nuint)capacity * (nuint)_stride);
        _basePtr        = (byte*)NativeBuffer.AllocZeroedAligned(_bytesAllocated);
    }

    /// <summary>Pre-faults every page of the backing ring and attempts <c>VirtualLock</c> on Windows. Cold path; call before use.</summary>
    public void PreFaultAndLock() => NativeBuffer.PreFaultAndLock(_basePtr, _bytesAllocated);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ref int PublishedAt(long pos) =>
        ref Unsafe.AsRef<int>(_basePtr + (pos & _mask) * _stride);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private ref T ValueAt(long pos) =>
        ref Unsafe.AsRef<T>(_basePtr + (pos & _mask) * _stride + 64);

    /// <summary>
    /// Attempts to publish an item. Returns false when the ring is full. Any producer thread; one
    /// <see cref="Interlocked.CompareExchange(ref long, long, long)"/> per successful publish.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPublish(in T item)
    {
        while (true)
        {
            long claimed   = Volatile.Read(ref _claimedTail.Value);
            long wrapPoint = claimed - Capacity;
            long hc        = Volatile.Read(ref _headCache.Value);

            if (hc <= wrapPoint)
            {
                // Ring looks full: refresh from the real head.
                hc = Volatile.Read(ref _head.Value);
                Volatile.Write(ref _headCache.Value, hc);
                if (hc <= wrapPoint)
                    return false;
            }

            if (Interlocked.CompareExchange(ref _claimedTail.Value, claimed + 1, claimed) == claimed)
            {
                ValueAt(claimed) = item;
                Volatile.Write(ref PublishedAt(claimed), 1);
                return true;
            }
            // CAS lost: another producer claimed this position; retry.
        }
    }

    /// <summary>
    /// Claims the free range of up to <paramref name="items"/>.Length positions with one CAS, then writes each slot
    /// and sets its flag with a <see cref="Volatile.Write(ref int, int)"/> (release per slot; no full fence).
    /// Returns the count published (0 when full or empty). Any producer thread.
    /// Head-of-line stall: a producer descheduled between its CAS and its flag writes blocks delivery for all
    /// producers until it resumes (same for <see cref="TryPublish"/>); 0.1 has no abandonment path.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int TryPublishBatch(ReadOnlySpan<T> items)
    {
        if (items.Length == 0) return 0;
        while (true)
        {
            long claimed = Volatile.Read(ref _claimedTail.Value);
            // An old cache under-counts; one newer than claimed over-counts, but then _claimedTail moved and the CAS fails.
            long free = Capacity - (claimed - Volatile.Read(ref _headCache.Value));
            if (free < items.Length)
            {
                long hc = Volatile.Read(ref _head.Value);
                Volatile.Write(ref _headCache.Value, hc);
                free = Capacity - (claimed - hc);
                if (free <= 0) return 0;
            }
            int k = (int)Math.Min(free, items.Length);
            if (Interlocked.CompareExchange(ref _claimedTail.Value, claimed + k, claimed) != claimed) continue;
            for (int i = 0; i < k; i++)
            {
                ValueAt(claimed + i) = items[i];
                Volatile.Write(ref PublishedAt(claimed + i), 1);           // release per slot; no full fence
            }
            return k;
        }
    }

    /// <summary>Attempts to consume an item. Returns false when the head slot is not yet flagged. Consumer thread only.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryConsume(out T item)
    {
        long pos = _head.Value;

        if (Volatile.Read(ref PublishedAt(pos)) == 0)
        {
            Unsafe.SkipInit(out item);
            return false;
        }

        item = ValueAt(pos);
        Unsafe.InitBlockUnaligned(ref Unsafe.As<T, byte>(ref ValueAt(pos)), 0, (uint)sizeof(T));
        Volatile.Write(ref PublishedAt(pos), 0);
        Volatile.Write(ref _head.Value, pos + 1);
        return true;
    }

    /// <summary>
    /// Consumes up to <paramref name="dest"/>.Length items, stopping at the first unflagged slot. One flag
    /// <see cref="Volatile.Read(ref int)"/> and one <see cref="Volatile.Write(ref int, int)"/> per slot, one
    /// <see cref="Volatile.Write(ref long, long)"/> of the head at the end. Returns the item count written. Consumer thread only.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int TryConsumeBatch(Span<T> dest)
    {
        long pos = _head.Value;
        int  n   = 0;

        while (n < dest.Length)
        {
            if (Volatile.Read(ref PublishedAt(pos + n)) == 0) break;
            dest[n] = ValueAt(pos + n);
            Unsafe.InitBlockUnaligned(ref Unsafe.As<T, byte>(ref ValueAt(pos + n)), 0, (uint)sizeof(T));
            Volatile.Write(ref PublishedAt(pos + n), 0);
            n++;
        }

        if (n > 0)
            Volatile.Write(ref _head.Value, pos + n);

        return n;
    }

    /// <summary>Resets the counters and clears every slot and flag. Not thread-safe: call only when producers and consumer are idle.</summary>
    public void Reset()
    {
        _claimedTail.Value = 0;
        Volatile.Write(ref _headCache.Value, 0);
        _head.Value        = 0;
        NativeBuffer.Clear(_basePtr, _bytesAllocated);
    }

    /// <summary>
    /// Frees the native ring, nulls its pointer and zeroes the mask, so a later slot access faults at null + 0 or
    /// null + 64 (<see cref="NullReferenceException"/>) for every ring size. Exceptions: on a ring that was full,
    /// <see cref="TryPublish"/> and <see cref="TryPublishBatch"/> return false/0 without touching memory, and
    /// <see cref="Capacity"/>, <see cref="Count"/> and <see cref="IsFull"/> read counters only.
    /// <see cref="Reset"/> after Dispose is undefined: it clears through the null base and can fault fatally.
    /// Idempotent; no finalizer.
    /// Call only when producer and consumer are stopped; not thread-safe.
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        NativeBuffer.FreeAligned(_basePtr, _bytesAllocated);
        _basePtr = null;
        _mask = 0;
    }
}
