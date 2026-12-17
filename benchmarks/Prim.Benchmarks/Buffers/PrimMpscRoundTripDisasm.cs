using BenchmarkDotNet.Attributes;
using Prim.Buffers;

namespace Prim.Benchmarks.Buffers;

/// <summary>
/// R7 disassembly proof: Prim <see cref="MpscRing{T}"/> slot addressing computes the stride per type (for
/// <see cref="Entry64"/>: a <c>shl …,7</c> scale, no <c>_stride</c> field load), and the consume path holds no
/// <c>lock or dword ptr [rsp],0</c> and no <c>mfence</c>. One method per class, so the <c>-asm.md</c> holds only this probe.
/// </summary>
[DisassemblyDiagnoser(maxDepth: 2, printSource: true)]
public class PrimMpscRoundTripDisasm
{
    private const int Capacity = 1024;

    private MpscRing<Entry64> _ring = null!;
    private Entry64 _item;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _ring = new MpscRing<Entry64>(Capacity);
        _item = new Entry64 { A = 42, B = 99 };
    }

    [GlobalCleanup]
    public void GlobalCleanup() => _ring.Dispose();

    /// <summary>Publish one item, then consume it (the single-item round trip).</summary>
    [Benchmark]
    public bool PublishConsume()
    {
        _ring.TryPublish(in _item);
        return _ring.TryConsume(out _);
    }
}
