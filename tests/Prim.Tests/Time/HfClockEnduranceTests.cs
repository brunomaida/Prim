using System;
using System.Globalization;
using System.Threading;
using FluentAssertions;
using Prim.Time;
using Xunit;
using Xunit.Abstractions;

namespace Prim.Tests.Time;

/// <summary>Spec § 5.4b Endurance: <see cref="HfClock.UtcNanos"/> under the policy in effect, for <c>PRIM_ENDURANCE_MINUTES</c> (default 60).</summary>
[Collection("HfClockAnchor")]
public sealed class HfClockEnduranceTests
{
    private const long NanosPerMilli = 1_000_000;

    private readonly ITestOutputHelper _output;

    public HfClockEnduranceTests(ITestOutputHelper output) => _output = output;

    [Fact, Trait("Category", "Endurance")]
    public void HfClock_UtcNanos_NeverDecreases_LongRun()
    {
        int minutes = ReadMinutes();
        _ = HfClock.UtcNanos;                               // seals the policy and starts the resync thread
        ResyncPolicy policy = HfClock.Gate.Seal();
        policy.Mode.Should().Be(ResyncMode.Periodic);       // fail before the long run, not after it
        int readers = Math.Max(1, Math.Min(4, Environment.ProcessorCount / 2));
        var results = new ReaderResult[readers];
        var threads = new Thread[readers];
        using var stop = new ManualResetEventSlim();
        for (int i = 0; i < readers; i++)
        {
            int slot = i;
            threads[i] = new Thread(() => results[slot] = Read(stop)) { IsBackground = true };
        }

        int version0 = UtcAnchor.VersionForTests;
        long maxDeviationNs = 0;
        try
        {
            foreach (var t in threads)
                t.Start();

            long end = HfClock.NowTicks + minutes * 60L * HfClock.Frequency;
            while (HfClock.NowTicks < end)
            {
                Thread.Sleep(1_000);
                long utc = HfClock.UtcNanos;
                long system = (DateTime.UtcNow.Ticks - DateTime.UnixEpoch.Ticks) * 100;
                maxDeviationNs = Math.Max(maxDeviationNs, Math.Abs(utc - system));
            }
        }
        finally
        {
            stop.Set();
            foreach (var t in threads)
                t.Join();
        }

        int publishes = (UtcAnchor.VersionForTests - version0) / 2;
        long reads = 0, decreases = 0, longestFlatTicks = 0;
        foreach (var r in results)
        {
            reads += r.Reads;
            decreases += r.Decreases;
            longestFlatTicks = Math.Max(longestFlatTicks, r.LongestFlatTicks);
        }

        long longestFlatNs = HfClock.TicksToNanos(longestFlatTicks);
        _output.WriteLine(string.Create(CultureInfo.InvariantCulture,
            $"minutes={minutes} policy={policy.Mode}/{policy.IntervalMs}ms readers={readers} reads={reads} publishes={publishes} decreases={decreases} longestFlatNs={longestFlatNs} maxDeviationNs={maxDeviationNs}"));

        foreach (var r in results)
        {
            r.Reads.Should().BePositive();
            r.Decreases.Should().Be(0);
        }

        // Each publish adds 2 to the version, so this floor is half the expected publishes.
        (UtcAnchor.VersionForTests - version0).Should().BeGreaterThanOrEqualTo(minutes * 60_000 / policy.IntervalMs);
        longestFlatNs.Should().BeLessThanOrEqualTo((policy.IntervalMs + 100) * NanosPerMilli);
    }

    private static int ReadMinutes()
    {
        string? raw = Environment.GetEnvironmentVariable("PRIM_ENDURANCE_MINUTES");
        if (string.IsNullOrEmpty(raw))
            return 60;

        int minutes = int.Parse(raw, CultureInfo.InvariantCulture);
        minutes.Should().BePositive("PRIM_ENDURANCE_MINUTES must be at least 1");
        return minutes;
    }

    private static ReaderResult Read(ManualResetEventSlim stop)
    {
        long reads = 1, decreases = 0, longestFlatTicks = 0;
        long prev = HfClock.UtcNanos;
        long flatStart = HfClock.NowTicks;
        while (!stop.IsSet)
        {
            long before = HfClock.NowTicks;
            long next = HfClock.UtcNanos;
            reads++;
            if (next == prev)
            {
                // Lower bound of the flat run: tick after the first read of the value to tick before this one.
                longestFlatTicks = Math.Max(longestFlatTicks, before - flatStart);
                continue;
            }

            if (next < prev)
                decreases++;
            prev = next;
            flatStart = HfClock.NowTicks;
        }

        return new ReaderResult(reads, decreases, longestFlatTicks);
    }

    private readonly record struct ReaderResult(long Reads, long Decreases, long LongestFlatTicks);
}
