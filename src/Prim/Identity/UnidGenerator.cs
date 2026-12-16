using System;
using System.Threading;
using Prim.Time;

namespace Prim.Identity;

/// <summary>
/// Monotonic, time-ordered 64-bit ID generator.
/// </summary>
/// <remarks>
/// Layout: [42b unix-ms timestamp | 22b counter].
/// <list type="bullet">
///   <item>42 bits of milliseconds ≈ year 2109 overflow-free.</item>
///   <item>22-bit counter wraps at ~4M IDs/ms; the counter starts at a 16-bit random
///   offset at process startup so that two processes generating IDs in the same
///   millisecond begin at different counter positions, reducing cross-process collision
///   probability from 100% to ~1/65536 per ID pair.</item>
/// </list>
/// Thread-safe: counter incremented via <see cref="Interlocked.Increment(ref long)"/>.
/// </remarks>
internal static class UnidGenerator
{
    private static long _counter;

    static UnidGenerator()
    {
        // 16-bit random starting offset — cross-process entropy without stealing counter bits.
        _counter = Random.Shared.NextInt64() & 0xFFFFL;
    }

    /// <summary>Returns the next unique 64-bit value, time-ordered within the same process.</summary>
    /// <param name="clock">Source of the millisecond timestamp; not null-checked here.</param>
    public static long Next(IClock clock)
    {
        long ms      = clock.UtcNanos / 1_000_000;
        long counter = Interlocked.Increment(ref _counter) & 0x3FFFFF; // 22-bit wrap
        // [42b ms | 22b counter]
        return (ms << 22) | counter;
    }
}
