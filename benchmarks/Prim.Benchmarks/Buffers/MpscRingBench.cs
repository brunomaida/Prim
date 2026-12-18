using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Prim.Benchmarks.Baselines;
using Prim.Buffers;

namespace Prim.Benchmarks.Buffers;

/// <summary>
/// Parity of <see cref="MpscRing{T}"/> against the frozen Relay v1.2.0 <c>MpscRingBuffer</c> on one thread
/// (no contention). Shapes match Relay <c>MpscBenchmarks</c>; each parity category has the Relay method as its
/// baseline. <c>RoundTrip_Batch32_PrimOnly</c> has no Relay baseline (Relay v1.2.0 has no MPSC batch publish):
/// record only, its Ratio cell stays empty and it is not a parity row.
/// </summary>
[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class MpscRingBench
{
    private const int BatchSize = 32;
    private const int SubNsOps = 1024; // sub-ns ops loop per invoke so the timer resolves them

    private RelayMpscRingBuffer<Entry64> _relayRing = null!;
    private RelayMpscRingBuffer<Entry64> _relayRingFull = null!;
    private MpscRing<Entry64> _primRing = null!;
    private MpscRing<Entry64> _primRingFull = null!;
    private Entry64[] _batch = null!;
    private Entry64[] _scratch = null!;
    private Entry64 _item;

    // 64 -> 8 KB, 1024 -> 128 KB, 65536 -> 8 MB (stride 128 B for Entry64)
    [Params(64, 1024, 65536)]
    public int Capacity;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _item = new Entry64 { A = 42, B = 99 };

        _relayRing = new RelayMpscRingBuffer<Entry64>(Capacity);
        _primRing = new MpscRing<Entry64>(Capacity);

        _relayRingFull = new RelayMpscRingBuffer<Entry64>(Capacity);
        _primRingFull = new MpscRing<Entry64>(Capacity);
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

    /// <summary>Single producer, no contention: CAS + flag write, then flag read + clear. Looped: one CAS round trip per op.</summary>
    [Benchmark(Baseline = true, OperationsPerInvoke = SubNsOps), BenchmarkCategory("RoundTrip_NoContention")]
    public int Relay_RoundTrip_NoContention()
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

    /// <summary>Single producer, no contention: CAS + flag write, then flag read + clear. Looped: one CAS round trip per op.</summary>
    [Benchmark(OperationsPerInvoke = SubNsOps), BenchmarkCategory("RoundTrip_NoContention")]
    public int Prim_RoundTrip_NoContention()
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

    /// <summary>Failed publish on a full ring: head-cache refresh + early exit. Looped: sub-ns per op.</summary>
    [Benchmark(Baseline = true, OperationsPerInvoke = SubNsOps), BenchmarkCategory("TryPublish_Full")]
    public int Relay_TryPublish_Full()
    {
        var ring = _relayRingFull;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
            if (ring.TryPublish(in _item)) hits++;
        return hits;
    }

    /// <summary>Failed publish on a full ring: head-cache refresh + early exit. Looped: sub-ns per op.</summary>
    [Benchmark(OperationsPerInvoke = SubNsOps), BenchmarkCategory("TryPublish_Full")]
    public int Prim_TryPublish_Full()
    {
        var ring = _primRingFull;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
            if (ring.TryPublish(in _item)) hits++;
        return hits;
    }

    /// <summary>Failed consume on an empty ring: Volatile.Read(flag) + early exit. Looped: sub-ns per op.</summary>
    [Benchmark(Baseline = true, OperationsPerInvoke = SubNsOps), BenchmarkCategory("TryConsume_Empty")]
    public int Relay_TryConsume_Empty()
    {
        var ring = _relayRing;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
            if (ring.TryConsume(out _)) hits++;
        return hits;
    }

    /// <summary>Failed consume on an empty ring: Volatile.Read(flag) + early exit. Looped: sub-ns per op.</summary>
    [Benchmark(OperationsPerInvoke = SubNsOps), BenchmarkCategory("TryConsume_Empty")]
    public int Prim_TryConsume_Empty()
    {
        var ring = _primRing;
        int hits = 0;
        for (int i = 0; i < SubNsOps; i++)
            if (ring.TryConsume(out _)) hits++;
        return hits;
    }

    /// <summary>Prim-only, no Relay baseline: range-claim publish of 32, then consume 32. Record only.</summary>
    [Benchmark, BenchmarkCategory("RoundTrip_Batch32_PrimOnly")]
    public int PrimOnly_RoundTrip_Batch32()
    {
        _primRing.TryPublishBatch(_batch);
        return _primRing.TryConsumeBatch(_scratch);
    }
}
