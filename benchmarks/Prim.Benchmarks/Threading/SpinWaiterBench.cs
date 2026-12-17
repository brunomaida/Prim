using BenchmarkDotNet.Attributes;
using Prim.Threading;

namespace Prim.Benchmarks.Threading;

/// <summary>
/// Cost of one <see cref="SpinWaiter.Wait"/> per policy. Record only: no budget, the first run is the baseline.
/// <c>SpinThenYield</c> yields once every 256 waits, so its mean carries 1/256 of a <c>Thread.Yield</c>.
/// </summary>
[MemoryDiagnoser]
public class SpinWaiterBench
{
    private const int Waits = 1024; // loop per invoke so the timer resolves one wait

    // Never readonly: a defensive copy would drop the yield counter.
    private SpinWaiter _busySpin = new(SpinPolicy.BusySpin);
    private SpinWaiter _spinThenYield = new(SpinPolicy.SpinThenYield);

    [Benchmark(OperationsPerInvoke = Waits)]
    public void BusySpin_Wait()
    {
        for (int i = 0; i < Waits; i++)
            _busySpin.Wait();
    }

    [Benchmark(OperationsPerInvoke = Waits)]
    public void SpinThenYield_Wait()
    {
        for (int i = 0; i < Waits; i++)
            _spinThenYield.Wait();
    }
}
