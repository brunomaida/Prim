using System.Runtime.CompilerServices;

namespace Prim.Time;

/// <summary>Production <see cref="IClock"/>; reads the same tick source and UTC anchor as <see cref="HfClock"/>.</summary>
public sealed class SystemClock : IClock
{
    /// <summary>The process-wide instance.</summary>
    public static readonly SystemClock Instance = new();

    private SystemClock()
    {
    }

    /// <inheritdoc />
    public long NowTicks
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => HfClock.NowTicks;
    }

    /// <inheritdoc />
    public long UtcNanos
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => HfClock.UtcNanos;
    }
}
