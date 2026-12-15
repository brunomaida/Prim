using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Prim.Time;

/// <summary>High-resolution monotonic tick source and tick-to-nanosecond conversion.</summary>
public static class HfClock
{
    private const long NanosPerSecond = 1_000_000_000;
    private const long Frequency100Ns = 10_000_000;

    private static readonly long s_frequency = Stopwatch.Frequency;
    private static readonly bool s_is100Ns = s_frequency == Frequency100Ns;

    /// <summary>Ticks per second of <see cref="NowTicks"/>.</summary>
    public static long Frequency => s_frequency;

    /// <summary>Current monotonic tick count.</summary>
    public static long NowTicks
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Stopwatch.GetTimestamp();
    }

    /// <summary>Converts ticks to nanoseconds at the host <see cref="Frequency"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long TicksToNanos(long ticks)
        => s_is100Ns ? ticks * 100 : TicksToNanos(ticks, s_frequency);

    /// <summary>Converts ticks to nanoseconds at <paramref name="frequency"/>; the split keeps the remainder product in range.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long TicksToNanos(long ticks, long frequency)
        => frequency == Frequency100Ns
            ? ticks * 100
            : (ticks / frequency) * NanosPerSecond + (ticks % frequency) * NanosPerSecond / frequency;
}
