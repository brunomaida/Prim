using BenchmarkDotNet.Attributes;
using Prim.Benchmarks.Baselines;
using Prim.Buffers;

namespace Prim.Benchmarks.Buffers;

/// <summary>
/// Publish plus drain of small batches against the frozen Relay v1.2.0 ring. The drain buffer holds 256 items,
/// as in a Relay queue sink: a slow feed yields batches of a few items, which <c>RoundTrip_Batch32</c> does not show.
/// </summary>
[MemoryDiagnoser]
public class SpscSmallBatchBench
{
    private const int Capacity = 1024;

    private RelaySpscRingBuffer<Entry64> _relayRing = null!;
    private SpscRing<Entry64> _primRing = null!;
    private Entry64[] _batch = null!;
    private Entry64[] _scratch = null!;

    // 8 is the last batch size copied with a loop, 9 the first copied with spans
    [Params(1, 4, 8, 9, 16)]
    public int BatchSize;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _relayRing = new RelaySpscRingBuffer<Entry64>(Capacity);
        _primRing = new SpscRing<Entry64>(Capacity);
        _batch = new Entry64[BatchSize];
        _scratch = new Entry64[256];
        for (int i = 0; i < BatchSize; i++) _batch[i] = new Entry64 { A = i, B = 99 };
    }

    [GlobalCleanup]
    public void GlobalCleanup()
    {
        _relayRing.Dispose();
        _primRing.Dispose();
    }

    /// <summary>Publish one batch, then drain it in one call.</summary>
    [Benchmark(Baseline = true)]
    public int Relay_RoundTrip()
    {
        _relayRing.TryPublishBatch(_batch);
        return _relayRing.TryConsumeBatch(_scratch);
    }

    /// <summary>Publish one batch, then drain it in one call.</summary>
    [Benchmark]
    public int Prim_RoundTrip()
    {
        _primRing.TryPublishBatch(_batch);
        return _primRing.TryConsumeBatch(_scratch);
    }
}
