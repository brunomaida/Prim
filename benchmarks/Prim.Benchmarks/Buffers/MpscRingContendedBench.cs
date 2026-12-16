using System;
using System.Threading;
using BenchmarkDotNet.Attributes;
using Prim.Buffers;

namespace Prim.Benchmarks.Buffers;

/// <summary>
/// <see cref="MpscRing{T}"/> under producer contention: the bench thread drains while the producer threads publish.
/// Record only, with no Relay baseline. The row reads ns per item.
/// </summary>
[MemoryDiagnoser]
public class MpscRingContendedBench
{
    private const int RingCapacity = 1024;
    private const int TotalItems = 400_000; // constant: OperationsPerInvoke cannot follow Producers

    private MpscRing<Entry64> _ring = null!;
    private Barrier _start = null!;
    private Thread[] _threads = null!;
    private volatile bool _stop;

    [Params(2, 4)]
    public int Producers;

    [GlobalSetup]
    public void GlobalSetup()
    {
        if (TotalItems % Producers != 0) throw new InvalidOperationException(nameof(Producers));

        _ring = new MpscRing<Entry64>(RingCapacity);
        _start = new Barrier(Producers + 1);
        _stop = false;

        int itemsPerProducer = TotalItems / Producers;
        _threads = new Thread[Producers];
        for (int i = 0; i < Producers; i++)
        {
            _threads[i] = new Thread(() => Produce(itemsPerProducer)) { IsBackground = true, Priority = ThreadPriority.Highest };
            _threads[i].Start();
        }
    }

    [GlobalCleanup]
    public void GlobalCleanup()
    {
        _stop = true;
        _start.SignalAndWait();
        foreach (var thread in _threads) thread.Join();
        _start.Dispose();
        _ring.Dispose();
    }

    /// <summary>Releases the producers, then consumes every item they publish.</summary>
    [Benchmark(OperationsPerInvoke = TotalItems)]
    public long Drain()
    {
        var ring = _ring;
        var spin = new SpinWait();
        long sum = 0;
        int received = 0;

        _start.SignalAndWait();
        while (received < TotalItems)
        {
            if (ring.TryConsume(out var item))
            {
                sum += item.A;
                received++;
                spin.Reset();
            }
            else spin.SpinOnce(sleep1Threshold: -1); // Sleep(1) would dominate the measurement
        }
        return sum;
    }

    private void Produce(int count)
    {
        var item = new Entry64 { A = 42, B = 99 };
        while (true)
        {
            _start.SignalAndWait();
            if (_stop) return;

            var spin = new SpinWait();
            for (int i = 0; i < count; i++)
            {
                while (!_ring.TryPublish(in item)) spin.SpinOnce(sleep1Threshold: -1);
                spin.Reset();
            }
        }
    }
}
