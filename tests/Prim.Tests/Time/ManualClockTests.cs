using System;
using FluentAssertions;
using Prim.Time;
using Xunit;

namespace Prim.Tests.Time;

public sealed class ManualClockTests
{
    [Fact]
    public void ManualClock_Advance_MovesNowTicksAndUtcNanosTogether()
    {
        var clock = new ManualClock();

        clock.Advance(HfClock.Frequency);

        clock.NowTicks.Should().Be(HfClock.Frequency);
        clock.UtcNanos.Should().Be(1_000_000_000);
    }

    [Fact]
    public void ManualClock_Advance_Negative_Throws()
    {
        var clock = new ManualClock();

        var act = () => clock.Advance(-1);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void ManualClock_Advance_Overflow_ThrowsAndNeverWraps()
    {
        var clock = new ManualClock();
        const long Step = long.MaxValue / 50;
        int advanced = 0;

        // 10 MHz host: the first call overflows the nanosecond conversion; any host: the 51st overflows the sum.
        var act = () =>
        {
            for (int i = 0; i < 51; i++)
            {
                clock.Advance(Step);
                advanced++;
            }
        };

        act.Should().Throw<OverflowException>();
        clock.NowTicks.Should().Be(advanced * Step);
        // Each Advance truncates its sub-ns remainder, so the sum trails the one-shot conversion by under 1 ns per call.
        clock.UtcNanos.Should().BeCloseTo(HfClock.TicksToNanos(clock.NowTicks), (ulong)advanced);
    }

    [Fact]
    public void ManualClock_SetUtcNanos_Forward_Sets()
    {
        var clock = new ManualClock();

        clock.SetUtcNanos(42);

        clock.UtcNanos.Should().Be(42);
    }

    [Fact]
    public void ManualClock_SetUtcNanos_Backwards_Throws()
    {
        var clock = new ManualClock();
        clock.SetUtcNanos(100);

        var act = () => clock.SetUtcNanos(99);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }
}
