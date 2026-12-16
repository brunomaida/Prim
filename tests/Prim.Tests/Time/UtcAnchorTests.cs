using System;
using System.Reflection;
using FluentAssertions;
using Prim.Time;
using Xunit;

namespace Prim.Tests.Time;

public sealed class UtcAnchorTests
{
    private static readonly long F = HfClock.Frequency;
    private static readonly ulong OneTickNs = (ulong)Math.Max(1, HfClock.TicksToNanos(1));

    private const long PrevSw0 = 0;
    private const long PrevUtc0 = 1_000_000_000;
    private const long Cap = 500_000_000;

    [Fact]
    public void UtcAnchor_SelectMinGap_PicksSmallestBracketMidpoint()
    {
        long t0 = DateTime.UnixEpoch.Ticks + 1_000;
        long t1 = DateTime.UnixEpoch.Ticks + 2_000;
        long t2 = DateTime.UnixEpoch.Ticks + 3_000;
        ReadOnlySpan<(long Sw1, long UtcTicks, long Sw2)> samples = [(100, t0, 140), (200, t1, 210), (300, t2, 330)];

        var (sw, utcNs) = UtcAnchor.SelectMinGap(samples);

        sw.Should().Be(205);
        utcNs.Should().Be((t1 - DateTime.UnixEpoch.Ticks) * 100);
    }

    [Fact]
    public void UtcAnchor_SelectMinGap_TieKeepsFirstSample()
    {
        long t0 = DateTime.UnixEpoch.Ticks + 1_000;
        ReadOnlySpan<(long Sw1, long UtcTicks, long Sw2)> samples = [(100, t0, 110), (200, t0 + 1, 210)];

        UtcAnchor.SelectMinGap(samples).Sw.Should().Be(105);
    }

    [Fact]
    public void UtcAnchor_Project_BeforeOrigin_HoldsFlat()
    {
        UtcAnchor.Project(F, 5, 0).Should().Be(5);
    }

    [Fact]
    public void UtcAnchor_Reanchor_AheadSample_IsTaken()
    {
        var (sw0, utc0) = UtcAnchor.Reanchor(PrevSw0, PrevUtc0, F, 2_100_000_000, F, 0, Cap);

        sw0.Should().Be(F);
        utc0.Should().Be(2_100_000_000);
    }

    [Fact]
    public void UtcAnchor_Reanchor_BehindSample_HoldsThenConverges()
    {
        var (sw0, utc0) = UtcAnchor.Reanchor(PrevSw0, PrevUtc0, F, 1_990_000_000, F, 0, Cap);

        sw0.Should().Be(F + HfClock.NanosToTicks(10_000_000, F));
        utc0.Should().Be(2_000_000_000);
        long now = sw0 + F;
        UtcAnchor.Project(sw0, utc0, now).Should().BeCloseTo(1_990_000_000 + HfClock.TicksToNanos(now - F), OneTickNs);
    }

    [Fact]
    public void UtcAnchor_Reanchor_BehindBeyondCap_HoldsOnlyTheCap()
    {
        var (sw0, utc0) = UtcAnchor.Reanchor(PrevSw0, PrevUtc0, F, 1_000_000_000, F, 0, Cap);

        sw0.Should().Be(F + HfClock.NanosToTicks(500_000_000, F));
        utc0.Should().Be(2_000_000_000);
    }

    [Fact]
    public void UtcAnchor_Reanchor_SampleDuringHold_NeverGoesBelowTheHeldValue()
    {
        var (_, utc0) = UtcAnchor.Reanchor(2 * F, 3_000_000_000, F, 2_500_000_000, F, 0, Cap);

        utc0.Should().BeGreaterThanOrEqualTo(3_000_000_000);
    }

    // d = sample's lead over the old projection at tPub, in margins; sampleAge = ticks between the sample and tPub.
    [Theory]
    [InlineData(false, 100.0, 0L, Cap)]         // far ahead
    [InlineData(false, 2.0, 0L, Cap)]           // ahead at the 2m boundary
    [InlineData(false, 1.5, 0L, Cap)]           // d in [m, 2m): hold 0
    [InlineData(false, 1.0, 0L, Cap)]
    [InlineData(false, 0.5, 0L, Cap)]           // d in [0, m): short hold
    [InlineData(false, 0.0, 0L, Cap)]           // exact line
    [InlineData(false, -0.5, 0L, Cap)]          // behind
    [InlineData(false, -10_000.0, 0L, Cap)]     // behind 10 ms at m = 1 µs
    [InlineData(false, -1e9, 0L, Cap)]          // behind beyond the cap
    [InlineData(false, 1.5, 0L, 0L)]            // maxHoldNs = 0
    [InlineData(false, -0.5, 0L, 0L)]
    [InlineData(false, -10_000.0, 0L, 0L)]
    [InlineData(false, 1.5, 3L, Cap)]           // sample taken shortly before tPub
    [InlineData(false, -0.5, 3L, Cap)]
    [InlineData(false, 1.0, 3L, Cap)]
    [InlineData(false, 1.9, 3L, Cap)]
    [InlineData(true, 1.5, 0L, Cap)]           // active hold on the old anchor
    [InlineData(true, 3.0, 0L, Cap)]
    [InlineData(true, -0.5, 0L, Cap)]
    [InlineData(true, -10_000.0, 0L, 0L)]
    public void UtcAnchor_Reanchor_NewReadsFromTPubMinusMargin_NeverBelowOldReadsToTPubPlusMargin(
        bool oldHold, double dMargins, long sampleAgeMargins, long maxHoldNs)
    {
        long m = Math.Max(1, HfClock.NanosToTicks(1_000, F));
        long mNs = HfClock.TicksToNanos(m);
        long tPub = 10 * F;
        (long prevSw0, long prevUtc0) = oldHold ? (tPub + F / 100, 5_000_000_000L) : (0L, 1_000_000_000L);
        long sw = tPub - sampleAgeMargins * m;
        long oldAtTPub = UtcAnchor.Project(prevSw0, prevUtc0, tPub);
        long utcNs = oldAtTPub + (long)(dMargins * mNs) - HfClock.TicksToNanos(tPub - sw);

        var (sw0, utc0) = UtcAnchor.Reanchor(prevSw0, prevUtc0, sw, utcNs, tPub, m, maxHoldNs);

        // Both lines are nondecreasing in `now`, so the extremes decide every pair of reads.
        long maxOld = UtcAnchor.Project(prevSw0, prevUtc0, tPub + m);
        long minNew = UtcAnchor.Project(sw0, utc0, tPub - m);
        minNew.Should().BeGreaterThanOrEqualTo(maxOld);
    }

    [Fact]
    public void UtcAnchor_MarginTicks_IsOneMicrosecondAtHostFrequency()
    {
        // Reflection: the margin is a private static; reading it runs the static ctor, as any UtcAnchor call does.
        var field = typeof(UtcAnchor).GetField("s_marginTicks", BindingFlags.NonPublic | BindingFlags.Static);

        field.Should().NotBeNull();
        ((long)field!.GetValue(null)!).Should().Be(HfClock.NanosToTicks(1_000, HfClock.Frequency));
    }

    [Fact]
    public void UtcAnchor_Reanchor_ExactSampleWithMargin_KeepsTheSameLine()
    {
        long margin = F / 1000;

        var (sw0, utc0) = UtcAnchor.Reanchor(PrevSw0, PrevUtc0, F, 2_000_000_000, F, margin, Cap);

        foreach (long now in new[] { F + margin, F + margin + 1, 2 * F, 10 * F })
            UtcAnchor.Project(sw0, utc0, now).Should().BeCloseTo(UtcAnchor.Project(PrevSw0, PrevUtc0, now), OneTickNs);
    }
}
