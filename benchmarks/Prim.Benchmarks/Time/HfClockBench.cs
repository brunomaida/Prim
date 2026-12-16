using System.Diagnostics;
using BenchmarkDotNet.Attributes;
using Prim.Time;

namespace Prim.Benchmarks.Time;

/// <summary>Spec § 5.5 budgets: <c>NowTicks</c> ratio ≤ 1.05 vs raw <c>Stopwatch.GetTimestamp()</c>; <c>UtcNanos</c> ≤ <c>NowTicks</c> + 2 ns; 0 B/op.</summary>
[MemoryDiagnoser]
[SimpleJob(launchCount: 3, iterationCount: 30)]
public class HfClockBench
{
    [Benchmark(Baseline = true)]
    public long StopwatchGetTimestamp() => Stopwatch.GetTimestamp();

    [Benchmark]
    public long NowTicks() => HfClock.NowTicks;

    [Benchmark]
    public long UtcNanos() => HfClock.UtcNanos;
}
