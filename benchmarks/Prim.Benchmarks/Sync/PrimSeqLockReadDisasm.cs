using BenchmarkDotNet.Attributes;
using Prim.Sync;

namespace Prim.Benchmarks.Sync;

/// <summary>
/// Reader fence proof: the Prim retry loop must hold no full fence on x64, and the two plain data loads must sit
/// between the two sequence loads. One method per class, so the <c>-asm.md</c> holds only this probe.
/// </summary>
[MemoryDiagnoser]
[DisassemblyDiagnoser(maxDepth: 2, printSource: true)]
public class PrimSeqLockReadDisasm
{
    private SeqLock _lock; // never readonly: a defensive copy would make TryEndRead always succeed
    private long _first;
    private long _second;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _first = 42;
        _second = 99;
    }

    /// <summary>One uncontended retry loop with plain data loads, as a caller writes it.</summary>
    [Benchmark]
    public long Read()
    {
        long sequence, first, second;
        do
        {
            sequence = _lock.BeginRead();
            first = _first;
            second = _second;
        }
        while (!_lock.TryEndRead(sequence));
        return first + second;
    }
}
