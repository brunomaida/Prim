using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Prim.Buffers;

/// <summary>
/// Lock-free single-producer/single-consumer ring for unmanaged types. Port of Relay v1.2.0
/// <c>SpscRingBuffer</c>. Head and tail use 128-byte padded structs to avoid false sharing.
/// Backing memory is 64-byte aligned native memory from <see cref="NativeBuffer"/>, so every slot
/// starts on a cache line when <c>sizeof(T)</c> is a multiple of 64.
/// </summary>
/// <typeparam name="T">Unmanaged element type.</typeparam>
public sealed unsafe class SpscRing<T> : IDisposable where T : unmanaged
{
    private const int LoopCopyMax = 8;   // measured with 64 B items: the loop wins on net9.0, ties with spans on net10.0

    private T*  _basePtr;                // null after Dispose: a use after Dispose faults at a null-page address
    private int _mask;                   // 0 after Dispose: every slot index maps to null + 0

    private PaddedLong _head;        // consumer-owned
    private PaddedLong _cachedTail;  // consumer-only snapshot of _tail; eliminates cross-core Volatile.Read on the fast path
    private PaddedLong _tail;        // producer-owned
    private PaddedLong _cachedHead;  // producer-only snapshot of _head; eliminates cross-core Volatile.Read on the fast path

    private bool _disposed;

    /// <summary>Number of slots in the ring.</summary>
    public int Capacity { get; }

    /// <summary>
    /// Current number of items (approximate, non-atomic). Any thread. May be transiently negative or stale
    /// when called off the producer/consumer threads.
    /// </summary>
    public int Count
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => (int)(Volatile.Read(ref _tail.Value) - Volatile.Read(ref _head.Value));
    }

    /// <summary>True when the ring has no free slot. Producer thread only: the tail read is non-volatile.</summary>
    public bool IsFull
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _tail.Value - Volatile.Read(ref _head.Value) >= Capacity;
    }

    /// <summary>True when no items are available. Consumer thread only: the head read is non-volatile.</summary>
    public bool IsEmpty
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _head.Value >= Volatile.Read(ref _tail.Value);
    }

    /// <param name="capacity">Must be a positive power of two.</param>
    /// <exception cref="ArgumentException"><paramref name="capacity"/> is not a positive power of two.</exception>
    /// <exception cref="OverflowException"><c>capacity * sizeof(T)</c> overflows <see cref="nuint"/> (32-bit process only).</exception>
    public SpscRing(int capacity)
    {
        if (capacity <= 0 || (capacity & (capacity - 1)) != 0)
            throw new ArgumentException("Capacity must be a positive power of two.", nameof(capacity));

        Capacity = capacity;
        _mask    = capacity - 1;
        _basePtr = (T*)NativeBuffer.AllocZeroedAligned(ByteLength);
    }

    internal T* BasePtrForTests => _basePtr;

    // Derived, not stored: a field would grow the object by 8 B.
    private nuint ByteLength => checked((nuint)Capacity * (nuint)sizeof(T));

    /// <summary>Pre-faults every page of the backing ring and attempts <c>VirtualLock</c> on Windows. Cold path; call before use.</summary>
    public void PreFaultAndLock() => NativeBuffer.PreFaultAndLock(_basePtr, ByteLength);

    /// <summary>Attempts to publish an item. Returns false when the ring is full. Producer thread only.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPublish(in T item)
    {
        long tail = _tail.Value;
        long wrap = tail - Capacity;
        if (_cachedHead.Value <= wrap)
        {
            _cachedHead.Value = Volatile.Read(ref _head.Value);
            if (_cachedHead.Value <= wrap) return false;
        }
        _basePtr[tail & _mask] = item;
        Volatile.Write(ref _tail.Value, tail + 1);
        return true;
    }

    /// <summary>Attempts to consume an item. Returns false when the ring is empty. Consumer thread only.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryConsume(out T item)
    {
        long head = _head.Value;
        if (head >= _cachedTail.Value)
        {
            _cachedTail.Value = Volatile.Read(ref _tail.Value);
            if (head >= _cachedTail.Value) { Unsafe.SkipInit(out item); return false; }
        }
        item = _basePtr[head & _mask];
        Volatile.Write(ref _head.Value, head + 1);
        return true;
    }

    /// <summary>
    /// Consumes up to <paramref name="dest"/>.Length items with one <see cref="Volatile.Read(ref long)"/> of the
    /// producer tail and one <see cref="Volatile.Write(ref long, long)"/> of the consumer head.
    /// Returns the item count written. Consumer thread only.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int TryConsumeBatch(Span<T> dest)
    {
        long head = _head.Value;
        if (head >= _cachedTail.Value)
        {
            _cachedTail.Value = Volatile.Read(ref _tail.Value);
            if (head >= _cachedTail.Value) return 0;
        }

        long available = _cachedTail.Value - head;
        int  n         = (int)Math.Min(available, dest.Length);

        T* basePtr = _basePtr;
        if (basePtr == null) ThrowDisposed();
        if (n <= LoopCopyMax)
        {
            int mask = _mask;   // a local: the JIT reloads the field after every store
            for (int i = 0; i < n; i++)
                dest[i] = basePtr[(head + i) & mask];
        }
        else
        {
            int idx   = (int)(head & _mask);
            int first = Math.Min(n, Capacity - idx);
            new ReadOnlySpan<T>(basePtr + idx, first).CopyTo(dest);
            if (first < n) new ReadOnlySpan<T>(basePtr, n - first).CopyTo(dest.Slice(first));
        }

        Volatile.Write(ref _head.Value, head + n);
        return n;
    }

    /// <summary>Reserves the next tail slot without writing it. Returns false when full. Producer thread only.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryReserveTail(out long tail)
    {
        tail = _tail.Value;
        long wrap = tail - Capacity;
        if (_cachedHead.Value <= wrap)
        {
            _cachedHead.Value = Volatile.Read(ref _head.Value);
            if (_cachedHead.Value <= wrap) return false;
        }
        return true;
    }

    /// <summary>Writes <paramref name="item"/> into the slot reserved by <see cref="TryReserveTail"/>. Not visible until <see cref="CommitTail"/>. Producer thread only.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void WriteSlot(long tail, in T item)
    {
        _basePtr[tail & _mask] = item;
    }

    /// <summary>
    /// Publishes the one slot at <paramref name="tail"/> by advancing the tail to <c>tail + 1</c>. The
    /// <see cref="Volatile.Write(ref long, long)"/> is the release; no caller fence is needed. Producer thread only.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CommitTail(long tail) =>
        Volatile.Write(ref _tail.Value, tail + 1);

    /// <summary>
    /// Publishes up to <paramref name="items"/>.Length items in one shot: reserves the free range, writes the
    /// slots, then one <see cref="Volatile.Write(ref long, long)"/> on tail, which is the release for every slot
    /// write. Returns the count published (0 when full). Producer thread only.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int TryPublishBatch(ReadOnlySpan<T> items)
    {
        if (items.Length == 0) return 0;

        long tail = _tail.Value;
        long wrap = tail - Capacity;
        if (_cachedHead.Value <= wrap + items.Length - 1)
        {
            _cachedHead.Value = Volatile.Read(ref _head.Value);
            if (_cachedHead.Value <= wrap) return 0;
        }

        long free = _cachedHead.Value - wrap;
        int  n    = (int)Math.Min(free, items.Length);

        T* basePtr = _basePtr;
        if (basePtr == null) ThrowDisposed();
        if (n <= LoopCopyMax)
        {
            int mask = _mask;   // a local: the JIT reloads the field after every store
            for (int i = 0; i < n; i++)
                basePtr[(tail + i) & mask] = items[i];
        }
        else
        {
            int idx   = (int)(tail & _mask);
            int first = Math.Min(n, Capacity - idx);
            items.Slice(0, first).CopyTo(new Span<T>(basePtr + idx, first));
            if (first < n) items.Slice(first, n - first).CopyTo(new Span<T>(basePtr, n - first));
        }

        Volatile.Write(ref _tail.Value, tail + n);
        return n;
    }

    /// <summary>Raises the documented use-after-Dispose fault before a batch copy reaches a null base.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    [DoesNotReturn]
    private static void ThrowDisposed() => throw new NullReferenceException();

    /// <summary>Resets head and tail to zero. Not thread-safe: call only when producer and consumer are idle.</summary>
    public void Reset() { _head.Value = 0; _tail.Value = 0; _cachedHead.Value = 0; _cachedTail.Value = 0; }

    /// <summary>
    /// Frees the native ring, nulls its pointer and zeroes the mask. After Dispose, on a ring that was full,
    /// <see cref="TryPublish"/> and <see cref="TryPublishBatch"/> return false/0 without touching memory; on an
    /// empty ring, <see cref="TryConsume"/> and <see cref="TryConsumeBatch"/> return false/0 without touching memory.
    /// <see cref="TryReserveTail"/>, <see cref="CommitTail"/> and <see cref="Reset"/> touch only managed fields.
    /// Any other slot access (including <see cref="WriteSlot"/>) faults at null + 0
    /// (<see cref="NullReferenceException"/>, mask 0). The invariant is that freed memory is never written.
    /// On a disposed ring that still holds items, TryConsumeBatch with an empty destination also throws
    /// NullReferenceException (0.1 returned 0).
    /// Idempotent; no finalizer.
    /// Call only when producer and consumer are stopped; not thread-safe.
    /// </summary>
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        NativeBuffer.FreeAligned(_basePtr, ByteLength);
        _basePtr = null;
        _mask = 0;
    }
}
