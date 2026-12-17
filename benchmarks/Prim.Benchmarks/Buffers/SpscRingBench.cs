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
    private const int SubNsOps = 1024; // sub-ns ops loop per invoke so the timer resolves them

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

    /// <summary>Failed consume on an empty ring: Volatile.Read(tail) + early exit. Looped: sub-ns per op.</summary>
    [Benchmark(Baseline = true, OperationsPerInvoke = SubNsOps), BenchmarkCategory("TryConsume_Empty")]
    public int Relay_TryConsume_Empty()
    {
        var ring = _relayRing;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
            if (ring.TryConsume(out _)) hits++;
        return hits;
    }

    /// <summary>Failed consume on an empty ring: Volatile.Read(tail) + early exit. Looped: sub-ns per op.</summary>
    [Benchmark(OperationsPerInvoke = SubNsOps), BenchmarkCategory("TryConsume_Empty")]
    public int Prim_TryConsume_Empty()
    {
        var ring = _primRing;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
            if (ring.TryConsume(out _)) hits++;
        return hits;
    }

    /// <summary>Publish then consume on the same thread; the ring never accumulates. Looped: ~1 ns per op.</summary>
    [Benchmark(Baseline = true, OperationsPerInvoke = SubNsOps), BenchmarkCategory("RoundTrip")]
    public int Relay_RoundTrip()
    {
        var ring = _relayRing;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
        {
            ring.TryPublish(in _item);
            if (ring.TryConsume(out _)) hits++;
        }
        return hits;
    }

    /// <summary>Publish then consume on the same thread; the ring never accumulates. Looped: ~1 ns per op.</summary>
    [Benchmark(OperationsPerInvoke = SubNsOps), BenchmarkCategory("RoundTrip")]
    public int Prim_RoundTrip()
    {
        var ring = _primRing;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
        {
            ring.TryPublish(in _item);
            if (ring.TryConsume(out _)) hits++;
        }
        return hits;
    }

    /// <summary>Failed publish on a full ring: Volatile.Read(head) + early exit. Looped: sub-ns per op.</summary>
    [Benchmark(Baseline = true, OperationsPerInvoke = SubNsOps), BenchmarkCategory("TryPublish_Full")]
    public int Relay_TryPublish_Full()
    {
        var ring = _relayRingFull;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
            if (ring.TryPublish(in _item)) hits++;
        return hits;
    }

    /// <summary>Failed publish on a full ring: Volatile.Read(head) + early exit. Looped: sub-ns per op.</summary>
    [Benchmark(OperationsPerInvoke = SubNsOps), BenchmarkCategory("TryPublish_Full")]
    public int Prim_TryPublish_Full()
    {
        var ring = _primRingFull;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
            if (ring.TryPublish(in _item)) hits++;
        return hits;
    }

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
