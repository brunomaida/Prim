using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Prim.Time;

/// <summary>
/// Process UTC anchor behind <see cref="HfClock.UtcNanos"/>: a seqlock-published (tick, UTC ns) origin, projected at the tick rate.
/// The only <c>DateTime.UtcNow</c> site in Prim (A3). The static ctor seals the policy, publishes the first sample and,
/// when periodic, starts the resync thread. That runs on the first <see cref="HfClock.UtcNanos"/> read (five UTC samples,
/// a thread start), so a composition root reads it once right after <see cref="HfClock.TryConfigure"/>.
/// Assumes the reader's and the writer's timer reads skew by less than the 1 µs margin (an out-of-order window).
/// </summary>
internal static class UtcAnchor
{
    private const int SampleCount = 5;
    private const long MarginNs = 1_000;

    private static readonly object s_writeLock = new();
    private static readonly int s_intervalMs;
    private static readonly long s_maxHoldNs;
    private static readonly long s_marginTicks;

    private static long s_swOrigin;
    private static long s_utcOriginNs;
    private static int s_version;
    private static bool s_anchored;   // guarded by s_writeLock; false only before the first publish

    static UtcAnchor()
    {
        ResyncPolicy policy = HfClock.Gate.Seal();
        s_intervalMs = policy.IntervalMs;
        s_maxHoldNs = policy.Mode == ResyncMode.Periodic ? policy.IntervalMs * 1_000_000L : 0;
        s_marginTicks = HfClock.NanosToTicks(MarginNs, HfClock.Frequency);
        // Warm-up: JIT Reanchor (both paths) and its callees here, not later inside a Publish odd window where readers spin.
        _ = Reanchor(0, 0, 0, 0, 0, s_marginTicks, s_maxHoldNs);
        Resync();
        if (policy.Mode == ResyncMode.Periodic)
        {
            var thread = new Thread(static () =>
            {
                while (true)
                {
                    Thread.Sleep(s_intervalMs); // [cold-path]
                    Resync();
                }
            })
            {
                IsBackground = true,
                Name = "Prim.HfClock.Resync",
                Priority = ThreadPriority.Normal,
            };
            thread.Start();
        }
    }

    /// <summary>Test accessor: the seqlock version, +2 per publish.</summary>
    internal static int VersionForTests => Volatile.Read(ref s_version);

    /// <summary>
    /// Seqlock read of the anchor; the timestamp sits inside the validated window. A reader retries only while a publish
    /// is in flight: one timer read plus <see cref="Reanchor"/> arithmetic (tens of ns, JIT-warmed), once per resync.
    /// Worst case: if the resync thread is preempted inside the odd window, every reader spins (<c>SpinWait(1)</c>) for up to a scheduler quantum (milliseconds).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long ReadUtcNanos()
    {
        while (true)
        {   // all loads acquire; the timestamp sits inside the window, so a validated read used the anchor in force at `now`
            int v1 = Volatile.Read(ref s_version);
            long sw0 = Volatile.Read(ref s_swOrigin);
            long utc0 = Volatile.Read(ref s_utcOriginNs);
            long now = Stopwatch.GetTimestamp();
            int v2 = Volatile.Read(ref s_version);
            if (v1 == v2 && (v1 & 1) == 0)
                return Project(sw0, utc0, now);
            Thread.SpinWait(1);
        }
    }

    /// <summary>UTC ns at tick <paramref name="now"/>; flat at <paramref name="utc0"/> while the origin is in the future (a hold).</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static long Project(long sw0, long utc0, long now)
        => utc0 + HfClock.TicksToNanos(Math.Max(0, now - sw0));

    /// <summary>Picks the sample with the narrowest tick bracket; returns its midpoint tick and Unix-epoch UTC ns. First wins a tie.</summary>
    internal static (long Sw, long UtcNs) SelectMinGap(ReadOnlySpan<(long Sw1, long UtcTicks, long Sw2)> samples)
    {
        int best = 0;
        for (int i = 1; i < samples.Length; i++)
        {
            if (samples[i].Sw2 - samples[i].Sw1 < samples[best].Sw2 - samples[best].Sw1)
                best = i;
        }

        var s = samples[best];
        return (s.Sw1 + (s.Sw2 - s.Sw1) / 2, (s.UtcTicks - DateTime.UnixEpoch.Ticks) * 100);
    }

    /// <summary>
    /// New origin for sample (<paramref name="sw"/>, <paramref name="utcNs"/>) published at <paramref name="tPub"/>. Pure.
    /// Ahead of the old projection from <c>tPub - margin</c> on: taken. Behind: hold flat at the old projection of
    /// <c>tPub + margin</c> for the deficit (capped at <paramref name="maxHoldNs"/>), then follow the sample's line.
    /// </summary>
    internal static (long Sw0, long Utc0) Reanchor(long prevSw0, long prevUtc0, long sw, long utcNs,
                                                  long tPub, long marginTicks, long maxHoldNs)
    {
        long target = Project(prevSw0, prevUtc0, tPub + marginTicks);
        if (utcNs + HfClock.TicksToNanos(tPub - marginTicks - sw) >= target)
            return (sw, utcNs);

        long sample = utcNs + HfClock.TicksToNanos(tPub - sw);
        long hold = Math.Clamp(target - sample, 0, maxHoldNs);
        return (tPub + HfClock.NanosToTicks(hold, HfClock.Frequency), target);
    }

    /// <summary>Samples system UTC and publishes it. Resync thread body; tests call it to re-converge.</summary>
    internal static void Resync()
    {
        var (sw, utcNs) = Sample();
        Publish(sw, utcNs);
    }

    /// <summary>Test seam (Log2 <c>CalibrateForTest</c>): publishes a given sample through <see cref="Reanchor"/>.</summary>
    internal static void PublishForTest(long sw, long utcNs) => Publish(sw, utcNs);

    private static (long Sw, long UtcNs) Sample()
    {
        Span<(long Sw1, long UtcTicks, long Sw2)> samples = stackalloc (long, long, long)[SampleCount];
        for (int i = 0; i < samples.Length; i++)
        {
            long sw1 = Stopwatch.GetTimestamp();
            long utc = DateTime.UtcNow.Ticks; // [cold-path]
            long sw2 = Stopwatch.GetTimestamp();
            samples[i] = (sw1, utc, sw2);
        }

        return SelectMinGap(samples);
    }

    private static void Publish(long sw, long utcNs)
    {
        lock (s_writeLock)   // writers: static ctor, resync thread, test seam
        {
            int v = s_version;
            Volatile.Write(ref s_version, v + 1);   // odd: write in progress
            Thread.MemoryBarrier();                 // odd marker visible before tPub and the pair stores
            if (s_anchored)                         // first publish: no prior anchor and no reader yet
                (sw, utcNs) = Reanchor(s_swOrigin, s_utcOriginNs, sw, utcNs, Stopwatch.GetTimestamp(), s_marginTicks, s_maxHoldNs);
            s_swOrigin = sw;
            s_utcOriginNs = utcNs;
            s_anchored = true;
            Volatile.Write(ref s_version, v + 2);   // even: stable (release)
        }
    }
}
