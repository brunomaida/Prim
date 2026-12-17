using System.Threading;
using BenchmarkDotNet.Attributes;
using Prim.Benchmarks.Baselines;
using Prim.Sync;

namespace Prim.Benchmarks.Sync;

/// <summary>
/// Spec § 5.5 budget: uncontended <see cref="SeqLock"/> read ≤ 2 ns x64, 0 B/op. <c>WaveRead</c> is the fenced
/// reader it replaces; <c>PlainRead</c> is the unguarded copy.
/// </summary>
[MemoryDiagnoser]
public class SeqLockBench
{
    private const int SubNsOps = 1024; // sub-ns ops loop per invoke so the timer resolves them

    // Never readonly: a defensive copy would make TryEndRead always succeed.
    private SeqLock _primLock;
    private WaveSeqLock _waveLock;
    private long _first;
    private long _second;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _first = 42;
        _second = 99;
    }

    /// <summary>Unguarded copy of the two longs. Volatile loads keep the JIT from hoisting them out of the loop.</summary>
    [Benchmark(Baseline = true, OperationsPerInvoke = SubNsOps)]
    public long PlainRead()
    {
        long sum = 0;
        for (int i = 0; i < SubNsOps; i++)
        {
            long first = Volatile.Read(ref _first);
            long second = Volatile.Read(ref _second);
            sum += first + second;
        }
        return sum;
    }

    /// <summary>Prim retry loop, uncontended.</summary>
    [Benchmark(OperationsPerInvoke = SubNsOps)]
    public long PrimRead()
    {
        long sum = 0;
        for (int i = 0; i < SubNsOps; i++)
        {
            long sequence, first, second;
            do
            {
                sequence = _primLock.BeginRead();
                first = _first;
                second = _second;
            }
            while (!_primLock.TryEndRead(sequence));
            sum += first + second;
        }
        return sum;
    }

    /// <summary>Wave retry loop, uncontended.</summary>
    [Benchmark(OperationsPerInvoke = SubNsOps)]
    public long WaveRead()
    {
        long sum = 0;
        for (int i = 0; i < SubNsOps; i++)
        {
            long sequence, first, second;
            do
            {
                sequence = _waveLock.BeginRead();
                first = _first;
                second = _second;
            }
            while (!_waveLock.TryEndRead(sequence));
            sum += first + second;
        }
        return sum;
    }

    /// <summary>One Prim write: begin, two stores, end. Record only.</summary>
    [Benchmark]
    public void WriteRound()
    {
        _primLock.BeginWrite();
        _first = 42;
        _second = 99;
        _primLock.EndWrite();
    }
}
