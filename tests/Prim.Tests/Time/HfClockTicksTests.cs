using System.Diagnostics;
using FluentAssertions;
using Prim.Time;
using Xunit;

namespace Prim.Tests.Time;

public sealed class HfClockTicksTests
{
    [Fact]
    public void HfClock_Frequency_EqualsStopwatchFrequency()
    {
        HfClock.Frequency.Should().Be(Stopwatch.Frequency);
    }

    [Fact]
    public void HfClock_NowTicks_LiesBetweenStopwatchReads()
    {
        var a = Stopwatch.GetTimestamp();
        var n = HfClock.NowTicks;
        var b = Stopwatch.GetTimestamp();

        n.Should().BeInRange(a, b);
    }

    [Theory]
    [InlineData(3L, 10_000_000L, 300L)]
    [InlineData(-3L, 10_000_000L, -300L)]
    [InlineData(5L, 1_000_000_000L, 5L)]
    [InlineData(long.MaxValue, 1_000_000_000L, long.MaxValue)]
    [InlineData(24_000_000L, 24_000_000L, 1_000_000_000L)]
    [InlineData(1L, 24_000_000L, 41L)]
    [InlineData(-1L, 24_000_000L, -41L)]
    [InlineData(3_000_000_000_000L, 3_000_000_000L, 1_000_000_000_000L)]
    public void HfClock_TicksToNanos_ConvertsPerFrequency(long ticks, long frequency, long expected)
    {
        HfClock.TicksToNanos(ticks, frequency).Should().Be(expected);
    }

    [Fact]
    public void HfClock_TicksToNanos_PublicMatchesInternalAtHostFrequency()
    {
        HfClock.TicksToNanos(1_234_567).Should().Be(HfClock.TicksToNanos(1_234_567, Stopwatch.Frequency));
    }
}
