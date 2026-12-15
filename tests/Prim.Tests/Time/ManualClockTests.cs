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
