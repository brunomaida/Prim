using BenchmarkDotNet.Attributes;
using Prim.Benchmarks.Baselines;

namespace Prim.Benchmarks.Buffers;

/// <summary>
/// R7 disassembly positive control: Relay v1.2.0 <c>TryPublishBatch</c> issues <c>Thread.MemoryBarrier()</c>,
/// so this method's x64 asm must hold a full fence (<c>lock or dword ptr [rsp],0</c>). One method per class,
/// so the <c>-asm.md</c> holds only this probe.
/// </summary>
[DisassemblyDiagnoser(maxDepth: 2, printSource: true)]
public class RelaySpscBatchDisasm
{
    private const int Capacity = 1024;
    private const int BatchSize = 32;

    private RelaySpscRingBuffer<Entry64> _ring = null!;
    private Entry64[] _batch = null!;
    private Entry64[] _scratch = null!;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _ring = new RelaySpscRingBuffer<Entry64>(Capacity);
        _batch = new Entry64[BatchSize];
        _scratch = new Entry64[BatchSize];
        for (int i = 0; i < BatchSize; i++) _batch[i] = new Entry64 { A = 42, B = 99 };
    }

    [GlobalCleanup]
    public void GlobalCleanup() => _ring.Dispose();

    /// <summary>Publish a batch of 32, then consume a batch of 32 (the <c>RoundTrip_Batch32</c> shape).</summary>
    [Benchmark]
    public int PublishBatch32()
    {
        _ring.TryPublishBatch(_batch);
        return _ring.TryConsumeBatch(_scratch);
    }
}
