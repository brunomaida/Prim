using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Prim.Sync;
using Xunit;

namespace Prim.Tests.Sync;

/// <summary>
/// Torn-read stress: one writer, four readers copying a two-cache-line payload with plain loads. Manual category:
/// excluded from the commit gate. On x64 neither test can detect a missing ARM64 read barrier (TSO keeps load order).
/// Async so the xUnit <c>Timeout</c> is enforced; an internal abort fires earlier so spinning workers exit.
/// </summary>
[Trait("Category", "Stress")]
public sealed class SeqLockStressTests
{
    private const int TimeoutMs = 60_000;
    private const long Writes = 10_000_000;
    private const int Readers = 4;
    private static readonly TimeSpan AbortAfter = TimeSpan.FromSeconds(55);

    /// <summary>8 words in two halves 64 B apart: spans at least 2 cache lines; the base is not 64 B-aligned.</summary>
    [StructLayout(LayoutKind.Explicit, Size = 128)]
    private struct Payload
    {
        [FieldOffset(0)] public long W0;
        [FieldOffset(8)] public long W1;
        [FieldOffset(16)] public long W2;
        [FieldOffset(24)] public long W3;
        [FieldOffset(64)] public long W4;
        [FieldOffset(72)] public long W5;
        [FieldOffset(80)] public long W6;
        [FieldOffset(88)] public long W7;

        public void Write(long i)
        {
            W0 = i ^ 0; W1 = i ^ 1; W2 = i ^ 2; W3 = i ^ 3;
            W4 = i ^ 4; W5 = i ^ 5; W6 = i ^ 6; W7 = i ^ 7;
        }

        public readonly bool IsTorn =>
            (W1 ^ 1) != W0 || (W2 ^ 2) != W0 || (W3 ^ 3) != W0 ||
            (W4 ^ 4) != W0 || (W5 ^ 5) != W0 || (W6 ^ 6) != W0 || (W7 ^ 7) != W0;
    }

    /// <summary>Test-only lock shape; struct-constrained so the harness is specialized and every call inlines.</summary>
    private interface ITestSeqLock
    {
        void BeginWrite();
        void EndWrite();
        long BeginRead();
        bool TryEndRead(long sequence);
    }

    private struct PrimSeqLock : ITestSeqLock
    {
        private SeqLock _inner;

        [MethodImpl(MethodImplOptions.AggressiveInlining)] public void BeginWrite() => _inner.BeginWrite();
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public void EndWrite() => _inner.EndWrite();
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public long BeginRead() => _inner.BeginRead();
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public bool TryEndRead(long sequence) => _inner.TryEndRead(sequence);
    }

    /// <summary>Positive control: never waits for an even sequence and validates every copy.</summary>
    private struct BrokenSeqLock : ITestSeqLock
    {
        private long _sequence;

        [MethodImpl(MethodImplOptions.AggressiveInlining)] public void BeginWrite() => Volatile.Write(ref _sequence, _sequence + 1);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public void EndWrite() => Volatile.Write(ref _sequence, _sequence + 1);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public long BeginRead() => Volatile.Read(ref _sequence);
        [MethodImpl(MethodImplOptions.AggressiveInlining)] public bool TryEndRead(long sequence) => true;
    }

    // Mutable class fields only: a readonly field or a by-value copy would lock a copy.
    private sealed class Shared<TLock> where TLock : struct, ITestSeqLock
    {
        public TLock Lock = default;
        public Payload Data;
        public int Done;
    }

    private readonly record struct ReaderStats(long Validated, long Failed, long Torn);

    [Fact(Timeout = TimeoutMs)]
    public async Task SeqLock_OneWriterFourReaders_NeverValidateATornCopy()
    {
        var (written, stats) = await RunTornReadHarness<PrimSeqLock>();

        written.Should().Be(Writes);
        for (int r = 0; r < Readers; r++)
        {
            stats[r].Validated.Should().BeGreaterThanOrEqualTo(1, $"reader {r} must validate at least once");
            stats[r].Failed.Should().BeGreaterThanOrEqualTo(1, $"reader {r} must overlap a write at least once");
            stats[r].Torn.Should().Be(0, $"reader {r} validated a torn copy");
        }
    }

    [Fact(Timeout = TimeoutMs)]
    public async Task SeqLock_Harness_DetectsBrokenLock()
    {
        var (written, stats) = await RunTornReadHarness<BrokenSeqLock>();

        written.Should().Be(Writes);
        long torn = 0;
        for (int r = 0; r < Readers; r++) torn += stats[r].Torn;
        torn.Should().BeGreaterThanOrEqualTo(1, "a harness that cannot see a tear voids the SeqLock stress test");
    }

    private static async Task<(long Written, ReaderStats[] Stats)> RunTornReadHarness<TLock>()
        where TLock : struct, ITestSeqLock
    {
        // xUnit 2 has no dynamic skip: fail clearly instead of running a harness that cannot race.
        Environment.ProcessorCount.Should().BeGreaterThanOrEqualTo(
            Readers + 1, "the torn-read harness needs one CPU per reader plus the writer to race");
        var shared = new Shared<TLock>();
        shared.Data.Write(0); // the i = 0 state, so a read before the first write is not torn
        using var abort = new CancellationTokenSource(AbortAfter);
        using var start = new Barrier(Readers + 1);
        var stats = new ReaderStats[Readers];
        long written = 0;

        var workers = new Task[Readers + 1];
        for (int r = 0; r < Readers; r++)
        {
            int id = r;
            workers[r] = StartWorker(() =>
            {
                long validated = 0, failed = 0, torn = 0;
                start.SignalAndWait();
                while (Volatile.Read(ref shared.Done) == 0)
                {
                    long sequence = shared.Lock.BeginRead();
                    Payload copy = shared.Data;
                    if (!shared.Lock.TryEndRead(sequence)) { failed++; continue; }
                    validated++;
                    if (copy.IsTorn) torn++;
                }
                stats[id] = new ReaderStats(validated, failed, torn);
            });
        }

        workers[Readers] = StartWorker(() =>
        {
            start.SignalAndWait();
            long i = 1;
            for (; i <= Writes; i++)
            {
                shared.Lock.BeginWrite();
                shared.Data.Write(i);
                shared.Lock.EndWrite();
                if ((i & 0x3FF) == 0)
                {
                    Thread.SpinWait(256); // idle gap outside the critical section, so readers can validate
                    if (abort.IsCancellationRequested) break;
                }
            }
            written = i - 1;
            Volatile.Write(ref shared.Done, 1);
        });

        await Task.WhenAll(workers);
        return (written, stats);
    }

    // LongRunning gives each worker a dedicated background thread, so a spinning worker never starves the pool.
    private static Task StartWorker(Action body) =>
        Task.Factory.StartNew(body, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
}
