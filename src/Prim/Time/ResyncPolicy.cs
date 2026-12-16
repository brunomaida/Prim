namespace Prim.Time;

/// <summary>How the UTC anchor behind <see cref="HfClock.UtcNanos"/> follows the system clock.</summary>
public enum ResyncMode : byte
{
    /// <summary>A background thread re-samples system UTC every <see cref="ResyncPolicy.IntervalMs"/>.</summary>
    Periodic,

    /// <summary>The anchor is sampled once; UTC then follows the tick counter only.</summary>
    Never,
}

/// <summary>Resync policy for the process UTC anchor. Set once, before the first UTC read.</summary>
/// <param name="Mode">Resync mode.</param>
/// <param name="IntervalMs">Resync period in milliseconds; at least 1 when <paramref name="Mode"/> is <see cref="ResyncMode.Periodic"/>.</param>
public readonly record struct ResyncPolicy(ResyncMode Mode, int IntervalMs)
{
    /// <summary>Periodic resync every 500 ms.</summary>
    public static ResyncPolicy Default { get; } = new(ResyncMode.Periodic, 500);
}
