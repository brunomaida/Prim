using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Prim.Time;

namespace Prim.Identity;

/// <summary>
/// Process-wide generator behind <see cref="Unid.NewId"/>: millisecond timestamp plus a shared 22-bit counter.
/// </summary>
/// <remarks>Layout, uniqueness and ordering are documented on <see cref="Unid"/> and <see cref="Unid.NewId"/>.</remarks>
internal static class UnidGenerator
{
    /// <summary>Most ids other calls may mint during one call before that call reads the clock again.</summary>
    private const long MaxInterleaved = 1 << 16;

    private static long _counter;

    static UnidGenerator()
    {
        // 16-bit random starting offset, inherited from Wave; it is not a cross-process guarantee.
        _counter = Random.Shared.NextInt64() & 0xFFFFL;
    }

    /// <summary>Returns the next value, under the conditions stated on <see cref="Unid.NewId"/>.</summary>
    /// <param name="clock">Source of the millisecond timestamp; not null-checked here.</param>
    public static long Next(IClock clock)
    {
        long before  = Volatile.Read(ref _counter);
        long ms      = clock.UtcNanos / 1_000_000;
        long counter = Interlocked.Increment(ref _counter);

        // Stalled between the two reads: ms may belong to an earlier counter wrap.
        if (counter - before > MaxInterleaved) return NextAfterStall(clock);

        // [42b ms | 22b counter]
        return (ms << 22) | (counter & 0x3FFFFF);
    }

    // Out of line: a loop in Next stops the JIT from inlining it.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static long NextAfterStall(IClock clock) => Next(clock);
}
