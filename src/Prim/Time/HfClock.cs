using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Prim.Time;

/// <summary>High-resolution monotonic tick source and tick-to-nanosecond conversion.</summary>
public static class HfClock
{
    private const long NanosPerSecond = 1_000_000_000;
    private const long Frequency100Ns = 10_000_000;
    private const long Frequency1Ns = 1_000_000_000;

    private static readonly long s_frequency = Stopwatch.Frequency;
    private static readonly bool s_is100Ns = s_frequency == Frequency100Ns;
    private static readonly bool s_is1Ns = s_frequency == Frequency1Ns;

    /// <summary>Ticks per second of <see cref="NowTicks"/>.</summary>
    public static long Frequency => s_frequency;

    /// <summary>Current monotonic tick count.</summary>
    public static long NowTicks
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Stopwatch.GetTimestamp();
    }

    /// <summary>
    /// UTC nanoseconds since the Unix epoch, projected from a process anchor at the tick rate. Never decreases.
    /// A backward resync holds the value flat until the system line catches up. The cap (one resync interval) applies per
    /// resync, so a large backward step stays flat for about its own size, spread over consecutive resyncs.
    /// Measure intervals with <see cref="NowTicks"/>, not with this value. The first read seals <see cref="TryConfigure"/>.
    /// </summary>
    public static long UtcNanos
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => UtcAnchor.ReadUtcNanos();
    }

    /// <summary>Gate for the resync policy; sealed by the first <see cref="UtcNanos"/> read.</summary>
    internal static PolicyGate Gate { get; } = new();

    /// <summary>
    /// Sets the resync policy. Returns <see langword="false"/> once the first <see cref="UtcNanos"/> read sealed it.
    /// Call it at the composition root, then read <see cref="UtcNanos"/> once there: the first read pays the anchor setup.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="policy"/> has an undefined mode, or is <see cref="ResyncMode.Periodic"/> with an interval below 1 ms.
    /// </exception>
    public static bool TryConfigure(in ResyncPolicy policy)
    {
        if (policy.Mode is not (ResyncMode.Periodic or ResyncMode.Never))
            throw new ArgumentOutOfRangeException(nameof(policy), policy.Mode, "Undefined resync mode.");
        if (policy.Mode == ResyncMode.Periodic && policy.IntervalMs < 1)
            throw new ArgumentOutOfRangeException(nameof(policy), policy.IntervalMs, "Periodic resync needs an interval of at least 1 ms.");
        return Gate.TryConfigure(policy);
    }

    /// <summary>Converts ticks to nanoseconds at the host <see cref="Frequency"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long TicksToNanos(long ticks)
        => s_is100Ns ? ticks * 100 : s_is1Ns ? ticks : TicksToNanos(ticks, s_frequency);

    /// <summary>Converts ticks to nanoseconds at <paramref name="frequency"/>; the split keeps the remainder product in range.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long TicksToNanos(long ticks, long frequency)
        => frequency == Frequency100Ns ? ticks * 100
            : frequency == Frequency1Ns ? ticks
            : (ticks / frequency) * NanosPerSecond + (ticks % frequency) * NanosPerSecond / frequency;

    /// <summary>Converts nanoseconds to ticks at <paramref name="frequency"/>, truncating toward zero; same split as <see cref="TicksToNanos(long, long)"/>.</summary>
    internal static long NanosToTicks(long ns, long frequency)
        => frequency == Frequency100Ns ? ns / 100
            : frequency == Frequency1Ns ? ns
            : (ns / NanosPerSecond) * frequency + (ns % NanosPerSecond) * frequency / NanosPerSecond;
}
