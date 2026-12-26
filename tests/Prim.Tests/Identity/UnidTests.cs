using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Prim.Identity;
using Prim.Time;
using Xunit;

namespace Prim.Tests.Identity;

public sealed class UnidTests
{
    private const int CounterBits = 22;
    private const long CounterMask = 0x3FFFFF;

    [Fact]
    public void UnidGenerator_UsesInjectedClock()
    {
        var clock = new ManualClock();
        clock.SetUtcNanos(1_700_000_000_123_456_789);

        long first = Unid.NewId(clock).Raw;
        long second = Unid.NewId(clock).Raw;

        (first >> CounterBits).Should().Be(1_700_000_000_123);
        (second >> CounterBits).Should().Be(1_700_000_000_123);
        (second & CounterMask).Should().NotBe(first & CounterMask);
    }

    [Fact]
    public void Unid_NewId_NullClock_Throws()
    {
        Action act = () => Unid.NewId(null!);

        act.Should().Throw<ArgumentNullException>().WithParameterName("clock");
    }

    [Theory]
    [InlineData("0123456789abcdef")]
    [InlineData("0123456789ABCDEF")]
    public void Unid_ParseToString_RoundTrips(string input)
    {
        Unid id = Unid.Parse(input);

        id.Raw.Should().Be(0x0123456789ABCDEF);
        id.ToString().Should().Be("0123456789abcdef");
    }

    [Theory]
    [InlineData("")]
    [InlineData("0123456789abcde")]
    [InlineData("0123456789abcdef0")]
    [InlineData("0123456789abcdeg")]
    public void Unid_TryParse_BadInput_ReturnsFalse(string input)
    {
        Unid.TryParse(input, out Unid id).Should().BeFalse();
        id.Should().Be(Unid.Empty);
    }

    [Fact]
    public void Unid_CompareTo_IsUnsigned()
    {
        new Unid(-1).CompareTo(new Unid(1)).Should().BePositive();
    }

    [Fact]
    public void NewId_CallStalledForOneCounterWrap_DoesNotRepeatId()
    {
        // The window absorbs ids that other test classes mint in parallel.
        const int Window = 100_000;
        const int Minted = (1 << CounterBits) + Window / 2;
        const long StallMs = 1_700_000_000_000;
        var ids = new HashSet<long>(Window);
        long ms = StallMs;
        bool stalled = false;
        var steady = new DelegateClock(() => ms * 1_000_000);
        var stalling = new DelegateClock(() =>
        {
            long read = ms;
            if (!stalled)
            {
                stalled = true;
                for (int i = 0; i < Minted; i++)
                {
                    if (i >= Window && i % 1_000 == 0) ms++; // far inside the documented call rate
                    long raw = Unid.NewId(steady).Raw;
                    if (i < Window) ids.Add(raw);
                }
            }
            return read * 1_000_000;
        });

        long late = Unid.NewId(stalling).Raw;

        ids.Should().HaveCount(Window);
        ids.Contains(late).Should().BeFalse();
        (late >> CounterBits).Should().Be(ms);
    }

    [Fact]
    public void NewId_EpochCrossedOnEveryClockRead_RestartsWithoutStackGrowth()
    {
        const int Restarts = 20;
        const int EpochIds = 1 << 16;
        var depths = new List<int>();
        var steady = new ManualClock();
        var slow = new DelegateClock(() =>
        {
            depths.Add(new StackTrace().FrameCount);
            for (int i = 0; depths.Count <= Restarts && i < EpochIds; i++) Unid.NewId(steady);
            return 1_700_000_000_000_000_000;
        });

        Unid.NewId(slow);

        depths.Count.Should().BeGreaterThan(Restarts);
        (depths[^1] - depths[1]).Should().BeLessThan(Restarts / 2); // growth only: the JIT may drop a frame midway
    }

    [Fact(Timeout = 60_000), Trait("Category", "Stress")]
    public async Task NewId_FourThreadsAdvancingClock_NoDuplicates()
    {
        // Total stays below the 2^22 wrap, so only a lost counter update can repeat an ID.
        const int Threads = 4;
        const int PerThread = 1_000_000;
        const int AdvanceEvery = 100_000;
        var clock = new ManualClock();
        clock.SetUtcNanos(1_800_000_000_000_000_000);
        var ids = new long[Threads * PerThread];
        using var start = new Barrier(Threads);

        var workers = Enumerable.Range(0, Threads).Select(t => Task.Factory.StartNew(() =>
        {
            start.SignalAndWait();
            for (int i = 0; i < PerThread; i++)
            {
                if (t == 0 && i % AdvanceEvery == 0) clock.Advance(HfClock.Frequency / 1_000);
                ids[t * PerThread + i] = Unid.NewId(clock).Raw;
            }
        }, TaskCreationOptions.LongRunning)).ToArray();
        await Task.WhenAll(workers);

        Array.Sort(ids);
        int duplicates = 0;
        for (int i = 1; i < ids.Length; i++)
            if (ids[i] == ids[i - 1]) duplicates++;
        duplicates.Should().Be(0);
    }

    private sealed class DelegateClock(Func<long> utcNanos) : IClock
    {
        public long NowTicks => 0;

        public long UtcNanos => utcNanos();
    }
}
