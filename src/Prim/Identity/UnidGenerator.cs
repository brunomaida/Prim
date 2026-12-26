using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Prim.Buffers;
using Prim.Time;

namespace Prim.Identity;

/// <summary>
/// Process-wide generator behind <see cref="Unid.NewId"/>: millisecond timestamp plus a shared 22-bit counter.
/// </summary>
/// <remarks>Layout, uniqueness and ordering are documented on <see cref="Unid"/> and <see cref="Unid.NewId"/>.</remarks>
internal static class UnidGenerator
{
    /// <summary>One epoch is 65,536 counter values. A call that crosses an epoch reads the clock again.</summary>
    private const int EpochShift = 16;

    private static long _counter;
    private static PaddedLong _epoch; // _counter >> EpochShift, on its own cache line: written once per epoch

    static UnidGenerator()
    {
        // 16-bit random starting offset, inherited from Wave; it is not a cross-process guarantee.
        _counter = Random.Shared.NextInt64() & 0xFFFFL;
    }

    /// <summary>Returns the next value, under the conditions stated on <see cref="Unid.NewId"/>.</summary>
    /// <param name="clock">Source of the millisecond timestamp; not null-checked here.</param>
    public static long Next(IClock clock)
    {
        long epoch   = Volatile.Read(ref _epoch.Value);
        long ms      = clock.UtcNanos / 1_000_000;
        long counter = Interlocked.Increment(ref _counter);

        // Epoch changed after the first read: ms may belong to an earlier counter wrap.
        if (counter >> EpochShift != epoch) return NextInNewEpoch(clock, counter >> EpochShift);

        // [42b ms | 22b counter]
        return (ms << 22) | (counter & 0x3FFFFF);
    }

    /// <summary>Raises the shared epoch to at least <paramref name="reached"/>, then starts the call again, until no epoch is crossed.</summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long NextInNewEpoch(IClock clock, long reached)
    {
        while (true)
        {
            long epoch = Volatile.Read(ref _epoch.Value);
            while (epoch < reached)
            {
                long prior = Interlocked.CompareExchange(ref _epoch.Value, reached, epoch);
                epoch = prior == epoch ? reached : prior;
            }

            // Same steps as Next: epoch, then clock, then counter.
            long ms      = clock.UtcNanos / 1_000_000;
            long counter = Interlocked.Increment(ref _counter);
            reached      = counter >> EpochShift;
            if (reached == epoch) return (ms << 22) | (counter & 0x3FFFFF);
        }
    }
}
