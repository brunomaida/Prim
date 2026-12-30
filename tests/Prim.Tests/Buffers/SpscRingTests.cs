using System;
using System.Runtime.InteropServices;
using FluentAssertions;
using Prim.Buffers;
using Xunit;

namespace Prim.Tests.Buffers;

public sealed unsafe class SpscRingTests
{
    [StructLayout(LayoutKind.Sequential, Size = 64)]
    private struct Entry64
    {
        public long A;
        public long B;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-4)]
    [InlineData(3)]
    [InlineData(1000)]
    public void SpscRing_CapacityNotPowerOfTwo_Throws(int capacity)
    {
        Action act = () => new SpscRing<long>(capacity).Dispose();

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void SpscRing_PublishConsume_PreservesFifo()
    {
        using var ring = new SpscRing<long>(8);
        long next = 0;

        for (long i = 0; i < 20; i++)
        {
            ring.TryPublish(i).Should().BeTrue();
            if (i % 3 == 2)
            {
                while (ring.TryConsume(out long v))
                    v.Should().Be(next++);
            }
        }

        while (ring.TryConsume(out long v))
            v.Should().Be(next++);

        next.Should().Be(20);
    }

    [Fact]
    public void SpscRing_TryPublish_WhenFull_ReturnsFalse()
    {
        using var ring = new SpscRing<long>(4);
        for (long i = 0; i < 4; i++)
            ring.TryPublish(i).Should().BeTrue();

        ring.IsFull.Should().BeTrue();
        ring.TryPublish(99).Should().BeFalse();
        ring.Count.Should().Be(4);
    }

    [Fact]
    public void SpscRing_TryConsume_WhenEmpty_ReturnsFalse()
    {
        using var ring = new SpscRing<long>(4);

        ring.IsEmpty.Should().BeTrue();
        ring.TryConsume(out _).Should().BeFalse();
    }

    [Fact]
    public void SpscRing_TryPublishBatch_AcrossWrap_PreservesOrder()
    {
        using var ring = new SpscRing<long>(8);
        for (long i = 0; i < 6; i++)
            ring.TryPublish(i).Should().BeTrue();
        for (int i = 0; i < 6; i++)
            ring.TryConsume(out _).Should().BeTrue();

        ReadOnlySpan<long> batch = [1, 2, 3, 4, 5, 6, 7, 8];
        ring.TryPublishBatch(batch).Should().Be(8);

        Span<long> dest = stackalloc long[8];
        ring.TryConsumeBatch(dest).Should().Be(8);
        for (int i = 0; i < 8; i++)
            dest[i].Should().Be(i + 1);
    }

    [Fact]
    public void SpscRing_TryPublishBatch_NearlyFull_PublishesOnlyFreeSlots()
    {
        using var ring = new SpscRing<long>(8);
        for (long i = 0; i < 5; i++)
            ring.TryPublish(i).Should().BeTrue();

        ReadOnlySpan<long> batch = [5, 6, 7, 8, 9, 10];
        ring.TryPublishBatch(batch).Should().Be(3);
        ring.Count.Should().Be(8);

        Span<long> dest = stackalloc long[8];
        ring.TryConsumeBatch(dest).Should().Be(8);
        for (int i = 0; i < 8; i++)
            dest[i].Should().Be(i);
    }

    [Fact]
    public void SpscRing_TryConsumeBatch_AcrossWrap_PreservesOrder()
    {
        using var ring = new SpscRing<long>(8);
        for (long i = 0; i < 6; i++)
            ring.TryPublish(i).Should().BeTrue();
        for (int i = 0; i < 6; i++)
            ring.TryConsume(out _).Should().BeTrue();
        for (long i = 1; i <= 8; i++)
            ring.TryPublish(i).Should().BeTrue();

        Span<long> dest = stackalloc long[8];
        ring.TryConsumeBatch(dest).Should().Be(8);
        for (int i = 0; i < 8; i++)
            dest[i].Should().Be(i + 1);
    }

    // Up to 8 items are copied with a loop, larger batches with one or two spans.
    [Theory]
    [InlineData(1), InlineData(7), InlineData(8), InlineData(9), InlineData(16), InlineData(32)]
    public void SpscRing_Batch_EveryStartOffset_PreservesOrderAndNeighbours(int size)
    {
        const int Capacity = 32;
        var batch = new long[size];
        var dest = new long[Capacity + 1];
        for (int offset = 0; offset < Capacity; offset++)
        {
            using var ring = new SpscRing<long>(Capacity);
            for (int i = 0; i < offset; i++)
            {
                ring.TryPublish(0).Should().BeTrue();
                ring.TryConsume(out _).Should().BeTrue();
            }
            for (int i = 0; i < size; i++) batch[i] = i + 1;
            Array.Fill(dest, -1);

            ring.TryPublishBatch(batch).Should().Be(size);
            int written = 0;
            for (int i = 0; i < Capacity; i++)
                if (ring.BasePtrForTests[i] != 0) written++;
            written.Should().Be(size, "offset {0}: only the batch slots are written", offset);

            ring.TryConsumeBatch(dest).Should().Be(size);
            dest.AsSpan(0, size).SequenceEqual(batch).Should().BeTrue("offset {0}", offset);
            dest[size].Should().Be(-1, "offset {0}: nothing past the batch", offset);
            ring.Count.Should().Be(0);
        }
    }

    // Both counts are above 8 items, so the span path is the one limited by free space and by the destination.
    [Fact]
    public void SpscRing_LargeBatch_EveryStartOffset_LimitedByFreeSpaceAndByDest()
    {
        const int Capacity = 32;
        var batch = new long[16];
        var dest = new long[Capacity];
        for (int offset = 0; offset < Capacity; offset++)
        {
            using var ring = new SpscRing<long>(Capacity);
            for (int i = 0; i < offset; i++)
            {
                ring.TryPublish(0).Should().BeTrue();
                ring.TryConsume(out _).Should().BeTrue();
            }
            for (int i = 0; i < 20; i++)
                ring.TryPublish(i).Should().BeTrue();
            for (int i = 0; i < batch.Length; i++) batch[i] = 20 + i;

            ring.TryPublishBatch(batch).Should().Be(12, "offset {0}: only 12 slots are free", offset);
            ring.TryConsumeBatch(dest.AsSpan(0, 12)).Should().Be(12, "offset {0}: dest holds 12", offset);
            ring.TryConsumeBatch(dest.AsSpan(12)).Should().Be(20, "offset {0}: the rest", offset);
            for (int i = 0; i < Capacity; i++)
                dest[i].Should().Be(i, "offset {0}, item {1}", offset, i);
        }
    }

    [Fact]
    public void SpscRing_Batch_ExactlyAtEnd_NoSecondSegment()
    {
        using var ring = new SpscRing<long>(8);
        for (long i = 0; i < 4; i++)
            ring.TryPublish(i).Should().BeTrue();
        for (int i = 0; i < 4; i++)
            ring.TryConsume(out _).Should().BeTrue();

        ReadOnlySpan<long> batch = [10, 11, 12, 13];
        ring.TryPublishBatch(batch).Should().Be(4);

        // Consume does not clear slots, so slots 0-3 still hold 0-3 unless a second segment wrote them.
        long* basePtr = ring.BasePtrForTests;
        for (int i = 0; i < 4; i++)
        {
            basePtr[i].Should().Be(i, "slot {0} is outside the batch", i);
            basePtr[4 + i].Should().Be(10 + i, "slot {0} holds batch item {1}", 4 + i, i);
        }

        Span<long> dest = stackalloc long[8];
        ring.TryConsumeBatch(dest).Should().Be(4);
        for (int i = 0; i < 4; i++)
            dest[i].Should().Be(10 + i);
    }

    [Fact]
    public void SpscRing_TryConsumeBatch_EmptyDest_ReturnsZero()
    {
        using var ring = new SpscRing<long>(4);
        ring.TryPublish(1).Should().BeTrue();

        ring.TryConsumeBatch(Span<long>.Empty).Should().Be(0);
        ring.Count.Should().Be(1);
    }

    [Fact]
    public void SpscRing_ReserveWriteCommit_PublishesOneItem()
    {
        using var ring = new SpscRing<long>(4);

        ring.TryReserveTail(out long tail).Should().BeTrue();
        ring.WriteSlot(tail, 42);
        ring.CommitTail(tail);

        ring.Count.Should().Be(1);
        ring.TryConsume(out long v).Should().BeTrue();
        v.Should().Be(42);
    }

    [Fact]
    public void SpscRing_Reset_EmptiesRing()
    {
        using var ring = new SpscRing<long>(4);
        for (long i = 0; i < 4; i++)
            ring.TryPublish(i).Should().BeTrue();

        ring.Reset();

        ring.Count.Should().Be(0);
        ring.IsEmpty.Should().BeTrue();
        ring.IsFull.Should().BeFalse();
        ring.TryConsume(out _).Should().BeFalse();
        ring.TryPublish(7).Should().BeTrue();
        ring.TryConsume(out long v).Should().BeTrue();
        v.Should().Be(7);
    }

    [Fact]
    public void SpscRing_PreFaultAndLock_RingStillUsable()
    {
        long before = NativeBuffer.BytesOutstanding;
        // 32 * 64 = 2048 B: below one page, so the last-byte touch hits a byte the page loop skipped.
        using (var ring = new SpscRing<Entry64>(32))
        {
            ring.PreFaultAndLock();

            ring.TryPublish(new Entry64 { A = 1, B = 2 }).Should().BeTrue();
            ring.TryConsume(out Entry64 e).Should().BeTrue();
            e.A.Should().Be(1);
            e.B.Should().Be(2);
            (NativeBuffer.BytesOutstanding - before).Should().Be(32 * 64);
        }

        (NativeBuffer.BytesOutstanding - before).Should().Be(0);
    }

    [Fact]
    public void SpscRing_DisposeTwice_DoesNotThrow()
    {
        var ring = new SpscRing<long>(4);
        ring.Dispose();

        Action act = ring.Dispose;

        act.Should().NotThrow();
    }

    [Fact]
    public void SpscRing_TryPublishAfterDispose_ThrowsNullReferenceException()
    {
        var ring = new SpscRing<long>(4);
        ring.Dispose();

        Action act = () => ring.TryPublish(1);

        act.Should().Throw<NullReferenceException>();
    }

    [Fact]
    public void SpscRing_UseAfterDisposeOfLargeRing_ThrowsNullReferenceException()
    {
        // 65536 * 64 B = 4 MiB; indices 2000 and 1500 sit 128000 B and 96000 B past the base, outside the null guard area.
        var ring = new SpscRing<Entry64>(65536);
        for (int i = 0; i < 2000; i++)
            ring.TryPublish(default).Should().BeTrue();
        for (int i = 0; i < 1500; i++)
            ring.TryConsume(out _).Should().BeTrue();
        ring.Dispose();

        Action publish = () => ring.TryPublish(default);
        Action consume = () => ring.TryConsume(out _);

        publish.Should().Throw<NullReferenceException>();
        consume.Should().Throw<NullReferenceException>();
    }

    [Fact]
    public void SpscRing_BatchAfterDisposeOfLargeRing_ThrowsNullReferenceException()
    {
        // Memmove raises its own NRE at a null base, so only the throw site proves the ring's check ran.
        var ring = new SpscRing<long>(65536);
        long[] items = new long[1024];
        ring.TryPublishBatch(items).Should().Be(1024);
        ring.Dispose();

        Action publish = () => ring.TryPublishBatch(items);
        Action consume = () => ring.TryConsumeBatch(new long[1024]);

        publish.Should().Throw<NullReferenceException>().Which.TargetSite!.Name.Should().Be("ThrowDisposed");
        consume.Should().Throw<NullReferenceException>().Which.TargetSite!.Name.Should().Be("ThrowDisposed");
    }

    [Fact]
    public void SpscRing_TryReserveTail_WhenFull_ReturnsFalse()
    {
        using var ring = new SpscRing<long>(4);
        for (long i = 0; i < 4; i++)
            ring.TryPublish(i).Should().BeTrue();

        ring.TryReserveTail(out _).Should().BeFalse();
        ring.Count.Should().Be(4);
    }

    [Fact]
    public void SpscRing_TryPublishBatch_WhenFull_ReturnsZero()
    {
        using var ring = new SpscRing<long>(4);
        for (long i = 0; i < 4; i++)
            ring.TryPublish(i).Should().BeTrue();

        ReadOnlySpan<long> batch = [9, 9];
        ring.TryPublishBatch(batch).Should().Be(0);
        ring.Count.Should().Be(4);
    }

    [Fact]
    public void SpscRing_TryPublishBatch_EmptySpan_ReturnsZero()
    {
        using var ring = new SpscRing<long>(4);

        ring.TryPublishBatch(ReadOnlySpan<long>.Empty).Should().Be(0);
        ring.Count.Should().Be(0);
    }

    [Fact]
    public void SpscRing_TryConsumeBatch_ShortDest_DrainsPartially()
    {
        using var ring = new SpscRing<long>(8);
        for (long i = 0; i < 5; i++)
            ring.TryPublish(i).Should().BeTrue();

        Span<long> dest = stackalloc long[3];
        ring.TryConsumeBatch(dest).Should().Be(3);
        dest[0].Should().Be(0);
        dest[1].Should().Be(1);
        dest[2].Should().Be(2);
        ring.Count.Should().Be(2);

        ring.TryConsume(out long next).Should().BeTrue();
        next.Should().Be(3);
    }

    [Fact]
    public void NativeBuffer_BytesOutstanding_ZeroAfterDispose()
    {
        long before = NativeBuffer.BytesOutstanding;

        var ring = new SpscRing<long>(1024);
        NativeBuffer.BytesOutstanding.Should().Be(before + 8192);

        ring.Dispose();
        NativeBuffer.BytesOutstanding.Should().Be(before);
    }

    [Fact]
    public void SpscRing_Footprint_IsCapacityTimesSizeOfT()
    {
        AssertFootprint<byte>(64);
        AssertFootprint<long>(64);
        AssertFootprint<Entry64>(64);
    }

    private static void AssertFootprint<T>(int capacity) where T : unmanaged
    {
        long before = NativeBuffer.BytesOutstanding;

        using (new SpscRing<T>(capacity))
            (NativeBuffer.BytesOutstanding - before).Should().Be((long)capacity * sizeof(T));

        (NativeBuffer.BytesOutstanding - before).Should().Be(0);
    }
}
