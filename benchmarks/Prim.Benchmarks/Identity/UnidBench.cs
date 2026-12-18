using BenchmarkDotNet.Attributes;
using Prim.Identity;
using Prim.Time;

namespace Prim.Benchmarks.Identity;

/// <summary>Record only: <c>Unid.NewId</c> over the system clock and a fixed manual clock; 0 B/op.</summary>
[MemoryDiagnoser]
public class UnidBench
{
    private const int Ops = 1024;

    // IClock-typed: callers inject the interface.
    private IClock _systemClock = null!;
    private IClock _manualClock = null!;

    [GlobalSetup]
    public void Setup()
    {
        _systemClock = SystemClock.Instance;
        _ = _systemClock.UtcNanos; // the first read pays the anchor setup

        var manual = new ManualClock();
        manual.SetUtcNanos(1_700_000_000_123_456_789);
        _manualClock = manual;
    }

    [Benchmark(OperationsPerInvoke = Ops)]
    public long NewId_SystemClock()
    {
        IClock clock = _systemClock;
        long acc = 0;
        for (int i = 0; i < Ops; i++)
            acc ^= Unid.NewId(clock).Raw;
        return acc;
    }

    [Benchmark(OperationsPerInvoke = Ops)]
    public long NewId_ManualClock()
    {
        IClock clock = _manualClock;
        long acc = 0;
        for (int i = 0; i < Ops; i++)
            acc ^= Unid.NewId(clock).Raw;
        return acc;
    }
}
