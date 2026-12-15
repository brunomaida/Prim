using System;
using System.Diagnostics;
using System.Threading;
using FluentAssertions;
using Prim.Time;
using Xunit;

namespace Prim.Tests.Time;

[CollectionDefinition("HfClockAnchor", DisableParallelization = true)]
public sealed class HfClockAnchorCollection
{
}

[Collection("HfClockAnchor")]
public sealed class HfClockUtcTests
{
    [Fact]
    public void HfClock_TryConfigure_AfterFirstUtcRead_ReturnsFalse()
    {
        _ = HfClock.UtcNanos;

        HfClock.TryConfigure(new ResyncPolicy(ResyncMode.Never, 0)).Should().BeFalse();
    }

    [Theory]
    [InlineData(ResyncMode.Periodic, 0)]
    [InlineData(ResyncMode.Periodic, -1)]
    [InlineData((ResyncMode)2, 500)]
    public void HfClock_TryConfigure_InvalidPolicy_Throws(ResyncMode mode, int intervalMs)
    {
        var act = () => HfClock.TryConfigure(new ResyncPolicy(mode, intervalMs));

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void HfClock_UtcNanos_NeverDecreases()
    {
        const int Readers = 4;
        const int Publishes = 2_000;
        // Leads around the live line (ns): behind, exact and ahead, so the clock keeps moving across old/new boundaries.
        long[] deltas = [-5_000, -2_500, -1_500, -1_000, -500, 0, 500, 1_000, 1_500, 2_500, 5_000];
        const long ReadMs = 200;
        int decreases = 0;
        var threads = new Thread[Readers];
        using var start = new Barrier(Readers + 1);
        for (int i = 0; i < Readers; i++)
        {
            threads[i] = new Thread(() =>
            {
                start.SignalAndWait();
                long end = Stopwatch.GetTimestamp() + ReadMs * Stopwatch.Frequency / 1000;
                long prev = HfClock.UtcNanos;
                while (Stopwatch.GetTimestamp() < end)
                {
                    long next = HfClock.UtcNanos;
                    if (next < prev)
                        Interlocked.Increment(ref decreases);
                    prev = next;
                }
            }) { IsBackground = true };
            threads[i].Start();
        }

        try
        {
            start.SignalAndWait();
            long t0 = Stopwatch.GetTimestamp();
            long step = ReadMs * Stopwatch.Frequency / 1000 / Publishes;
            for (int i = 0; i < Publishes; i++)
            {
                long due = t0 + i * step;
                while (Stopwatch.GetTimestamp() < due)
                    Thread.Yield();
                long utc = HfClock.UtcNanos;
                UtcAnchor.PublishForTest(Stopwatch.GetTimestamp(), utc + deltas[i % deltas.Length]);
            }

            foreach (var t in threads)
                t.Join();
        }
        finally
        {
            UtcAnchor.Resync();
        }

        decreases.Should().Be(0);
    }

    [Fact]
    public void HfClock_UtcNanos_MatchesSystemUtcWithin5ms()
    {
        long utc = HfClock.UtcNanos;
        long system = (DateTime.UtcNow.Ticks - DateTime.UnixEpoch.Ticks) * 100;

        Math.Abs(utc - system).Should().BeLessThan(5_000_000);
    }

    [Fact]
    public void SystemClock_ReadsTheHfClockAnchor()
    {
        long a = HfClock.UtcNanos;
        long s = SystemClock.Instance.UtcNanos;
        long b = HfClock.UtcNanos;
        s.Should().BeInRange(a, b);

        long ta = HfClock.NowTicks;
        long ts = SystemClock.Instance.NowTicks;
        long tb = HfClock.NowTicks;
        ts.Should().BeInRange(ta, tb);
    }

    [Theory]
    [InlineData(300L, 10_000_000L, 3L)]
    [InlineData(-300L, 10_000_000L, -3L)]
    [InlineData(1_000_000_000L, 24_000_000L, 24_000_000L)]
    [InlineData(-1_000_000_001L, 24_000_000L, -24_000_000L)]
    [InlineData(10_000_000L, 1_000_000_000L, 10_000_000L)]
    [InlineData(-7L, 1_000_000_000L, -7L)]
    [InlineData(1_000_000_000_000L, 3_000_000_000L, 3_000_000_000_000L)]
    public void HfClock_NanosToTicks_ConvertsPerFrequency(long ns, long frequency, long expected)
    {
        HfClock.NanosToTicks(ns, frequency).Should().Be(expected);
    }
}
