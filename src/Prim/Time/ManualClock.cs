using System;
using System.Threading;

namespace Prim.Time;

/// <summary>Deterministic <see cref="IClock"/> for tests. Time moves only through explicit calls.</summary>
public sealed class ManualClock : IClock
{
    private long _nowTicks;
    private long _utcNanos;

    /// <summary>Creates a clock at tick 0 and UTC nanosecond 0.</summary>
    public ManualClock()
    {
    }

    /// <inheritdoc />
    public long NowTicks => Volatile.Read(ref _nowTicks);

    /// <inheritdoc />
    public long UtcNanos => Volatile.Read(ref _utcNanos);

    /// <summary>Advances both counters; UTC moves by the tick span converted to nanoseconds.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="ticks"/> is negative.</exception>
    public void Advance(long ticks)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(ticks);
        Volatile.Write(ref _nowTicks, _nowTicks + ticks);
        Volatile.Write(ref _utcNanos, _utcNanos + HfClock.TicksToNanos(ticks));
    }

    /// <summary>Sets UTC nanoseconds; it may not move backwards.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="ns"/> is below the current value.</exception>
    public void SetUtcNanos(long ns)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(ns, _utcNanos);
        Volatile.Write(ref _utcNanos, ns);
    }
}
