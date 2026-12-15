using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Prim.Buffers;
using Xunit;

namespace Prim.Tests.Buffers;

/// <summary>
/// Cross-thread ring stress. Manual category: excluded from the commit gate. Workers record the first failure and
/// stop; the test thread asserts after both join. Async so the xUnit <c>Timeout</c> is enforced; an internal abort
/// fires a little earlier so spinning workers exit with a clear message instead of leaking.
/// </summary>
[Trait("Category", "Stress")]
public sealed class RingStressTests
{
    private const int TimeoutMs = 60_000;
    private static readonly TimeSpan AbortAfter = TimeSpan.FromSeconds(55);

    /// <summary>64-byte payload whose 8 words all derive from the sequence: <c>w[i] = Seq ^ i</c>.</summary>
    [StructLayout(LayoutKind.Sequential, Size = 64)]
    private struct Stamped64
    {
        public long W0, W1, W2, W3, W4, W5, W6, W7;

        public readonly long Seq => W0;

        public static Stamped64 For(long seq) => new()
        {
            W0 = seq ^ 0, W1 = seq ^ 1, W2 = seq ^ 2, W3 = seq ^ 3,
            W4 = seq ^ 4, W5 = seq ^ 5, W6 = seq ^ 6, W7 = seq ^ 7,
        };

        public readonly bool IsConsistent =>
            W1 == (W0 ^ 1) && W2 == (W0 ^ 2) && W3 == (W0 ^ 3) &&
            W4 == (W0 ^ 4) && W5 == (W0 ^ 5) && W6 == (W0 ^ 6) && W7 == (W0 ^ 7);
    }

    private struct Tagged
    {
        public int Producer;
        public long Seq;
    }

    [Fact(Timeout = TimeoutMs)]
    public async Task SpscRing_TryPublishBatch_TwoThreads_PreservesOrderAndPayload()
    {
        const long Total = 10_000_000;
        const int MaxBatch = 64;
        using var ring = new SpscRing<Stamped64>(1024);
        using var abort = new CancellationTokenSource(AbortAfter);
        string? failure = null;
        long consumed = 0;

        var producer = StartWorker(() =>
        {
            var rng = new Random(42);
            var batch = new Stamped64[MaxBatch];
            long seq = 0;
            while (seq < Total)
            {
                int size = (int)Math.Min(rng.Next(1, MaxBatch + 1), Total - seq);
                for (int i = 0; i < size; i++) batch[i] = Stamped64.For(seq + i);

                int offset = 0;
                var spin = new SpinWait();
                while (offset < size)
                {
                    int n = ring.TryPublishBatch(batch.AsSpan(offset, size - offset));
                    if (n > 0) { offset += n; continue; }
                    if (abort.IsCancellationRequested) return;
                    spin.SpinOnce(sleep1Threshold: -1);
                }
                seq += size;
            }
        });

        var consumer = StartWorker(() =>
        {
            var buf = new Stamped64[MaxBatch];
            long expected = 0;
            var spin = new SpinWait();
            while (expected < Total)
            {
                int n = ring.TryConsumeBatch(buf);
                if (n == 0)
                {
                    if (abort.IsCancellationRequested) { failure = $"aborted after {expected} items"; return; }
                    spin.SpinOnce(sleep1Threshold: -1);
                    continue;
                }
                spin.Reset();
                for (int i = 0; i < n; i++)
                {
                    ref readonly var item = ref buf[i];
                    if (item.Seq != expected || !item.IsConsistent)
                    {
                        failure = $"item {expected}: seq {item.Seq}, consistent {item.IsConsistent}";
                        abort.Cancel();
                        return;
                    }
                    expected++;
                }
            }
            consumed = expected;
        });

        await Task.WhenAll(producer, consumer);

        failure.Should().BeNull();
        consumed.Should().Be(Total);
    }

    [Fact(Timeout = TimeoutMs)]
    public async Task MpscRing_FourProducers_PreservePerProducerOrder()
    {
        const int Producers = 4;
        const long PerProducer = 1_000_000;
        const long Total = Producers * PerProducer;
        const int MaxBatch = 32;
        using var ring = new MpscRing<Tagged>(1024);
        using var abort = new CancellationTokenSource(AbortAfter);
        using var start = new Barrier(Producers + 1);
        string? failure = null;
        long consumed = 0;
        var next = new long[Producers];

        var workers = new Task[Producers + 1];
        for (int p = 0; p < Producers; p++)
        {
            int id = p;
            workers[p] = StartWorker(() =>
            {
                var rng = new Random(42 + id);
                var batch = new Tagged[MaxBatch];
                long seq = 0;
                bool useBatch = false;
                start.SignalAndWait();
                while (seq < PerProducer)
                {
                    var spin = new SpinWait();
                    if (!useBatch)
                    {
                        var item = new Tagged { Producer = id, Seq = seq };
                        while (!ring.TryPublish(in item))
                        {
                            if (abort.IsCancellationRequested) return;
                            spin.SpinOnce(sleep1Threshold: -1);
                        }
                        seq++;
                    }
                    else
                    {
                        int size = (int)Math.Min(rng.Next(1, MaxBatch + 1), PerProducer - seq);
                        for (int i = 0; i < size; i++) batch[i] = new Tagged { Producer = id, Seq = seq + i };

                        int offset = 0;
                        while (offset < size)
                        {
                            int n = ring.TryPublishBatch(batch.AsSpan(offset, size - offset));
                            if (n > 0) { offset += n; continue; }
                            if (abort.IsCancellationRequested) return;
                            spin.SpinOnce(sleep1Threshold: -1);
                        }
                        seq += size;
                    }
                    useBatch = !useBatch;
                }
            });
        }

        workers[Producers] = StartWorker(() =>
        {
            var buf = new Tagged[64];
            long total = 0;
            var spin = new SpinWait();
            start.SignalAndWait();
            while (total < Total)
            {
                int n = ring.TryConsumeBatch(buf);
                if (n == 0)
                {
                    if (abort.IsCancellationRequested) { failure = $"aborted after {total} items"; return; }
                    spin.SpinOnce(sleep1Threshold: -1);
                    continue;
                }
                spin.Reset();
                for (int i = 0; i < n; i++)
                {
                    var item = buf[i];
                    // Seq == next proves strict increase and no duplicate per producer; ids out of range fail too.
                    if ((uint)item.Producer >= Producers || item.Seq != next[item.Producer])
                    {
                        failure = $"item {total}: producer {item.Producer}, seq {item.Seq}";
                        abort.Cancel();
                        return;
                    }
                    next[item.Producer]++;
                    total++;
                }
            }
            consumed = total;
        });

        await Task.WhenAll(workers);

        failure.Should().BeNull();
        consumed.Should().Be(Total);
        next.Should().AllBeEquivalentTo(PerProducer);
    }

    // LongRunning gives each worker a dedicated background thread, so a spinning worker never starves the pool.
    private static Task StartWorker(Action body) =>
        Task.Factory.StartNew(body, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
}
