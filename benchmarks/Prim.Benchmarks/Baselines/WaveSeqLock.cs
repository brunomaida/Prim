// Frozen benchmark baseline: Wave commit 30597275, src/libs/Wave.MarketQuant/Runtime/SeqLock.cs.
// Edits only: namespace, type name (internal WaveSeqLock), plus `using System.Threading` (no ImplicitUsings).
// The Thread.MemoryBarrier() calls stay: they are the reader fence positive control.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace Prim.Benchmarks.Baselines;

/// <summary>
/// Seqlock synchronization primitive — single-writer, multi-reader, zero heap allocation.
/// </summary>
/// <remarks>
/// Layout: 128 bytes, sequence counter at byte offset 64 (start of second cache line).
/// The first 64 bytes are padding to prevent false sharing between the writer's data
/// and the sequence counter on the same cache line.
/// <para>
/// Writer pattern:
/// <code>
/// seqLock.BeginWrite();
/// // mutate protected data
/// seqLock.EndWrite();
/// </code>
/// Reader pattern (retry loop):
/// <code>
/// T snapshot;
/// long seq;
/// do {
///     seq = seqLock.BeginRead();
///     snapshot = protectedData;  // copy
/// } while (!seqLock.TryEndRead(seq));
/// </code>
/// </para>
/// Only one writer at a time. Multiple concurrent readers are safe.
/// Do not copy this struct by value while a write or read is in progress.
/// </remarks>
[StructLayout(LayoutKind.Explicit, Size = 128)]
internal struct WaveSeqLock
{
    // Bytes 0–63: writer cache line (padding only; no declared field — Size=128 ensures allocation).
    // Bytes 64–71: sequence counter (even = consistent, odd = write in progress).
    [FieldOffset(64)] private long _sequence;
    // Bytes 72–127: tail padding (Size=128 ensures allocation).

    /// <summary>
    /// Marks the start of a write. Increments the sequence to an odd value, signalling write-in-progress.
    /// Must be paired with <see cref="EndWrite"/>.
    /// </summary>
    /// <remarks>
    /// Single-writer: a plain read + <c>Volatile.Write</c> is used, not
    /// <c>Interlocked.Increment</c> — the writer is the only mutator of <c>_sequence</c>, so the
    /// atomic read-modify-write (a <c>lock inc</c>) is unnecessary overhead. The release store
    /// pairs with the reader's acquire <c>Volatile.Read</c>.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void BeginWrite()
    {
        long seq = _sequence;
        Volatile.Write(ref _sequence, seq + 1L); // odd: write-in-progress signal
        Thread.MemoryBarrier();                  // prevent data writes from reordering before seq increment
    }

    /// <summary>
    /// Marks the end of a write. Increments the sequence to an even value, signalling consistent state.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void EndWrite()
    {
        Thread.MemoryBarrier();                  // prevent data writes from reordering after seq increment
        long seq = _sequence;
        Volatile.Write(ref _sequence, seq + 1L); // even: consistent-state signal
    }

    /// <summary>
    /// Waits until no write is in progress, then captures the current sequence number.
    /// Pairs with <see cref="TryEndRead"/> to detect torn reads.
    /// </summary>
    /// <returns>The current (even) sequence number to pass to <see cref="TryEndRead"/>.</returns>
    public long BeginRead()
    {
        long seq;
        while (true)
        {
            seq = Volatile.Read(ref _sequence);
            if ((seq & 1L) == 0L) break; // even = no write in progress
            Thread.SpinWait(4);
        }
        Thread.MemoryBarrier(); // acquire fence: all subsequent reads see the writer's data
        return seq;
    }

    /// <summary>
    /// Verifies that no write occurred while the caller was reading.
    /// </summary>
    /// <param name="expectedSeq">The sequence number returned by <see cref="BeginRead"/>.</param>
    /// <returns>
    /// <see langword="true"/> if the data read was consistent (no concurrent write);
    /// <see langword="false"/> if a write started or completed since <see cref="BeginRead"/>
    /// — caller must retry.
    /// </returns>
    public bool TryEndRead(long expectedSeq)
    {
        Thread.MemoryBarrier(); // release fence: all reads complete before the sequence check
        return Volatile.Read(ref _sequence) == expectedSeq;
    }
}
