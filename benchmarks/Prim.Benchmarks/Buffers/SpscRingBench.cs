using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Prim.Benchmarks.Baselines;
using Prim.Buffers;

namespace Prim.Benchmarks.Buffers;

/// <summary>
/// Parity of <see cref="SpscRing{T}"/> against the frozen Relay v1.2.0 <c>SpscRingBuffer</c> on one thread.
/// Shapes match Relay <c>RingBufferBenchmarks</c>; each category has the Relay method as its baseline.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class SpscRingBench
{
    private const int BatchSize = 32;

    private RelaySpscRingBuffer<Entry64> _relayRing = null!;
    private RelaySpscRingBuffer<Entry64> _relayRingFull = null!;
    private SpscRing<Entry64> _primRing = null!;
    private SpscRing<Entry64> _primRingFull = null!;
    private Entry64[] _batch = null!;
    private Entry64[] _scratch = null!;
    private Entry64 _item;

    // 64 -> 4 KB (L1), 1024 -> 64 KB (L2), 65536 -> 4 MB (L3 spill)
    [Params(64, 1024, 65536)]
    public int Capacity;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _item = new Entry64 { A = 42, B = 99 };

        _relayRing = new RelaySpscRingBuffer<Entry64>(Capacity);
        _primRing = new SpscRing<Entry64>(Capacity);

        _relayRingFull = new RelaySpscRingBuffer<Entry64>(Capacity);
        _primRingFull = new SpscRing<Entry64>(Capacity);
        for (int i = 0; i < Capacity; i++)
        {
            _relayRingFull.TryPublish(in _item);
            _primRingFull.TryPublish(in _item);
        }

        _batch = new Entry64[BatchSize];
        _scratch = new Entry64[BatchSize];
        for (int i = 0; i < BatchSize; i++) _batch[i] = _item;
    }

    [GlobalCleanup]
    public void GlobalCleanup()
    {
        _relayRing.Dispose();
        _relayRingFull.Dispose();
        _primRing.Dispose();
        _primRingFull.Dispose();
    }

    /// <summary>Failed consume on an empty ring: Volatile.Read(tail) + early exit.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory("TryConsume_Empty")]
    public bool Relay_TryConsume_Empty() => _relayRing.TryConsume(out _);

    /// <summary>Failed consume on an empty ring: Volatile.Read(tail) + early exit.</summary>
    [Benchmark, BenchmarkCategory("TryConsume_Empty")]
    public bool Prim_TryConsume_Empty() => _primRing.TryConsume(out _);

    /// <summary>Publish then consume on the same thread; the ring never accumulates.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory("RoundTrip")]
    public bool Relay_RoundTrip()
    {
        _relayRing.TryPublish(in _item);
        return _relayRing.TryConsume(out _);
    }

    /// <summary>Publish then consume on the same thread; the ring never accumulates.</summary>
    [Benchmark, BenchmarkCategory("RoundTrip")]
    public bool Prim_RoundTrip()
    {
        _primRing.TryPublish(in _item);
        return _primRing.TryConsume(out _);
    }

    /// <summary>Failed publish on a full ring: Volatile.Read(head) + early exit.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory("TryPublish_Full")]
    public bool Relay_TryPublish_Full() => _relayRingFull.TryPublish(in _item);

    /// <summary>Failed publish on a full ring: Volatile.Read(head) + early exit.</summary>
    [Benchmark, BenchmarkCategory("TryPublish_Full")]
    public bool Prim_TryPublish_Full() => _primRingFull.TryPublish(in _item);

    /// <summary>Publish a batch of 32, then consume a batch of 32.</summary>
    [Benchmark(Baseline = true), BenchmarkCategory("RoundTrip_Batch32")]
    public int Relay_RoundTrip_Batch32()
    {
        _relayRing.TryPublishBatch(_batch);
        return _relayRing.TryConsumeBatch(_scratch);
    }

    /// <summary>Publish a batch of 32, then consume a batch of 32.</summary>
    [Benchmark, BenchmarkCategory("RoundTrip_Batch32")]
    public int Prim_RoundTrip_Batch32()
    {
        _primRing.TryPublishBatch(_batch);
        return _primRing.TryConsumeBatch(_scratch);
    }
}
