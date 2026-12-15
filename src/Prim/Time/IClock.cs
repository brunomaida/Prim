namespace Prim.Time;

/// <summary>Injectable time source. Reads are allocation-free and make no syscall.</summary>
public interface IClock
{
    /// <summary>Monotonic high-resolution ticks, in <see cref="HfClock.Frequency"/> units.</summary>
    long NowTicks { get; }

    /// <summary>UTC nanoseconds since the Unix epoch. Never decreases.</summary>
    long UtcNanos { get; }
}
