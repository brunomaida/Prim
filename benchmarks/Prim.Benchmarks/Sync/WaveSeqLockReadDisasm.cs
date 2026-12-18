using BenchmarkDotNet.Attributes;
using Prim.Benchmarks.Baselines;

namespace Prim.Benchmarks.Sync;

/// <summary>
/// Reader fence positive control: the Wave retry loop calls <c>Thread.MemoryBarrier()</c> in both
/// <c>BeginRead</c> and <c>TryEndRead</c>, so the listing must hold two full fences or more.
/// Same shape as <see cref="PrimSeqLockReadDisasm"/>. One method per class.
/// </summary>
[MemoryDiagnoser]
[DisassemblyDiagnoser(maxDepth: 2, printSource: true)]
public class WaveSeqLockReadDisasm
{
    private WaveSeqLock _lock; // never readonly: a defensive copy would make TryEndRead always succeed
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
