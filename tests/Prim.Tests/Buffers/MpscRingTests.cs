using System;
using System.Runtime.InteropServices;
using FluentAssertions;
using Prim.Buffers;
using Xunit;

namespace Prim.Tests.Buffers;

public sealed unsafe class MpscRingTests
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
    public void MpscRing_CapacityNotPowerOfTwo_Throws(int capacity)
    {
        Action act = () => new MpscRing<long>(capacity).Dispose();

        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void MpscRing_PublishConsume_PreservesFifo()
    {
        using var ring = new MpscRing<long>(8);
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
    public void MpscRing_TryPublish_WhenFull_ReturnsFalse()
    {
        using var ring = new MpscRing<long>(4);
        for (long i = 0; i < 4; i++)
            ring.TryPublish(i).Should().BeTrue();

        ring.IsFull.Should().BeTrue();
        ring.TryPublish(99).Should().BeFalse();
        ring.Count.Should().Be(4);
    }

    [Fact]
    public void MpscRing_TryConsume_WhenEmpty_ReturnsFalse()
    {
        using var ring = new MpscRing<long>(4);

        ring.IsEmpty.Should().BeTrue();
        ring.TryConsume(out _).Should().BeFalse();
    }

    [Fact]
    public void MpscRing_TryPublishBatch_AcrossWrap_PreservesOrder()
    {
        using var ring = new MpscRing<long>(8);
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
    public void MpscRing_TryPublishBatch_NearlyFull_ClaimsOnlyFreeSlots()
    {
        using var ring = new MpscRing<long>(8);
        for (long i = 0; i < 5; i++)
            ring.TryPublish(i).Should().BeTrue();

        ReadOnlySpan<long> batch = [5, 6, 7, 8, 9, 10];
        ring.TryPublishBatch(batch).Should().Be(3);
        ring.IsFull.Should().BeTrue();
        ring.Count.Should().Be(8);

        Span<long> dest = stackalloc long[8];
        ring.TryConsumeBatch(dest).Should().Be(8);
        for (int i = 0; i < 8; i++)
            dest[i].Should().Be(i);
    }

    [Fact]
    public void MpscRing_TryPublishBatch_WhenFull_ReturnsZero()
    {
        using var ring = new MpscRing<long>(4);
        for (long i = 0; i < 4; i++)
            ring.TryPublish(i).Should().BeTrue();

        ReadOnlySpan<long> batch = [9, 9];
        ring.TryPublishBatch(batch).Should().Be(0);
        ring.Count.Should().Be(4);
    }

    [Fact]
    public void MpscRing_TryPublishBatch_EmptySpan_ReturnsZero()
    {
        using var ring = new MpscRing<long>(4);

        ring.TryPublishBatch(ReadOnlySpan<long>.Empty).Should().Be(0);
        ring.Count.Should().Be(0);
    }

    [Fact]
    public void MpscRing_TryConsumeBatch_ShortDest_DrainsPartially()
    {
        using var ring = new MpscRing<long>(8);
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
    public void MpscRing_TryConsumeBatch_EmptyDest_ReturnsZero()
    {
        using var ring = new MpscRing<long>(4);
        ring.TryPublish(1).Should().BeTrue();

        ring.TryConsumeBatch(Span<long>.Empty).Should().Be(0);
        ring.Count.Should().Be(1);
    }

    [Fact]
    public void MpscRing_TryConsume_SlotReuse_DeliversCorrectValues()
    {
        using var ring = new MpscRing<long>(2);

        for (long round = 0; round < 10; round++)
        {
            ring.TryPublish(round * 2).Should().BeTrue();
            ring.TryPublish(round * 2 + 1).Should().BeTrue();
            ring.TryConsume(out long a).Should().BeTrue();
            ring.TryConsume(out long b).Should().BeTrue();
            a.Should().Be(round * 2);
            b.Should().Be(round * 2 + 1);
            ring.IsEmpty.Should().BeTrue();
        }
    }

    [Fact]
    public void MpscRing_TryConsume_ZeroesSlotForReuse()
    {
        using var ring = new MpscRing<Entry64>(4);
        Entry64 filled = FilledEntry();
        ring.TryPublish(filled).Should().BeTrue();
        byte* basePtr = ring.BasePtrForTests;

        ring.TryConsume(out Entry64 item).Should().BeTrue();

        Bytes(item).ToArray().Should().OnlyContain(b => b == 0xAB);
        Payload(basePtr, 0).ToArray().Should().OnlyContain(b => b == 0);
    }

    [Fact]
    public void MpscRing_TryConsumeBatch_ZeroesConsumedSlotsOnly()
    {
        using var ring = new MpscRing<Entry64>(4);
        Entry64 filled = FilledEntry();
        for (int i = 0; i < 3; i++)
            ring.TryPublish(filled).Should().BeTrue();
        byte* basePtr = ring.BasePtrForTests;
        Span<Entry64> dest = stackalloc Entry64[2];

        ring.TryConsumeBatch(dest).Should().Be(2);

        Bytes(dest[1]).ToArray().Should().OnlyContain(b => b == 0xAB);
        Payload(basePtr, 0).ToArray().Should().OnlyContain(b => b == 0);
        Payload(basePtr, 1).ToArray().Should().OnlyContain(b => b == 0);
        Payload(basePtr, 2).ToArray().Should().OnlyContain(b => b == 0xAB);
    }

    [Fact]
    public void MpscRing_TryConsumeBatch_AcrossWrap_ZeroesWrappedSlots()
    {
        using var ring = new MpscRing<Entry64>(4);
        Entry64 filled = FilledEntry();
        Span<Entry64> dest = stackalloc Entry64[4];
        for (int i = 0; i < 3; i++)
            ring.TryPublish(filled).Should().BeTrue();
        ring.TryConsumeBatch(dest).Should().Be(3);
        for (int i = 0; i < 3; i++)
            ring.TryPublish(filled).Should().BeTrue();          // slots 3, 0, 1
        byte* basePtr = ring.BasePtrForTests;

        ring.TryConsumeBatch(dest).Should().Be(3);

        Payload(basePtr, 3).ToArray().Should().OnlyContain(b => b == 0);
        Payload(basePtr, 0).ToArray().Should().OnlyContain(b => b == 0);
        Payload(basePtr, 1).ToArray().Should().OnlyContain(b => b == 0);
    }

    [Fact]
    public void MpscRing_TryConsumeBatch_StopsAtUnflaggedSlot_LeavesItsPayload()
    {
        using var ring = new MpscRing<Entry64>(4);
        ring.TryPublish(FilledEntry()).Should().BeTrue();
        byte* basePtr = ring.BasePtrForTests;
        new Span<byte>(basePtr + 128 + 64, sizeof(Entry64)).Fill(0xAB);   // slot 1: payload written, flag not set
        Span<Entry64> dest = stackalloc Entry64[4];

        ring.TryConsumeBatch(dest).Should().Be(1);

        Payload(basePtr, 1).ToArray().Should().OnlyContain(b => b == 0xAB);
    }

    [Fact]
    public void MpscRing_Reset_ClearsFlagsAndEmptiesRing()
    {
        using var ring = new MpscRing<long>(4);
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
        ring.TryConsume(out _).Should().BeFalse();
    }

    [Fact]
    public void MpscRing_PreFaultAndLock_RingStillUsable()
    {
        long before = NativeBuffer.BytesOutstanding;
        // 16 * 128 = 2048 B: below one page, so the last-byte touch hits a byte the page loop skipped.
        using (var ring = new MpscRing<Entry64>(16))
        {
            ring.PreFaultAndLock();

            ring.TryPublish(new Entry64 { A = 1, B = 2 }).Should().BeTrue();
            ring.TryConsume(out Entry64 e).Should().BeTrue();
            e.A.Should().Be(1);
            e.B.Should().Be(2);
            (NativeBuffer.BytesOutstanding - before).Should().Be(16 * 128);
        }

        (NativeBuffer.BytesOutstanding - before).Should().Be(0);
    }

    [Fact]
    public void MpscRing_DisposeTwice_DoesNotThrow()
    {
        var ring = new MpscRing<long>(4);
        ring.Dispose();

        Action act = ring.Dispose;

        act.Should().NotThrow();
    }

    [Fact]
    public void MpscRing_TryPublishAfterDispose_ThrowsNullReferenceException()
    {
        var ring = new MpscRing<long>(4);
        ring.Dispose();

        Action act = () => ring.TryPublish(1);

        act.Should().Throw<NullReferenceException>();
    }

    [Fact]
    public void MpscRing_UseAfterDisposeOfLargeRing_ThrowsNullReferenceException()
    {
        // 65536 * 128 B stride = 8 MiB; positions 2000 and 1500 sit far past the null guard area unless the mask is zeroed.
        var ring = new MpscRing<Entry64>(65536);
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
    public void MpscRing_TryPublishBatch_FastPathOnEmptyRing_PublishesAll()
    {
        using var ring = new MpscRing<long>(8);

        ReadOnlySpan<long> batch = [1, 2, 3, 4, 5, 6, 7, 8];
        ring.TryPublishBatch(batch).Should().Be(8);
        ring.IsFull.Should().BeTrue();

        Span<long> dest = stackalloc long[8];
        ring.TryConsumeBatch(dest).Should().Be(8);
        for (int i = 0; i < 8; i++)
            dest[i].Should().Be(i + 1);
    }

    [Fact]
    public void MpscRing_TryPublishBatch_LargerThanCapacity_ClaimsCapacity()
    {
        using var ring = new MpscRing<long>(4);

        ReadOnlySpan<long> batch = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9];
        ring.TryPublishBatch(batch).Should().Be(4);
        ring.Count.Should().Be(4);

        Span<long> dest = stackalloc long[10];
        ring.TryConsumeBatch(dest).Should().Be(4);
        for (int i = 0; i < 4; i++)
            dest[i].Should().Be(i);
    }

    [Fact]
    public void MpscRing_Footprint_IsCapacityTimesStride()
    {
        AssertFootprint<byte>(64, 68);
        AssertFootprint<Odd3>(64, 68);
        AssertFootprint<long>(64, 72);
        AssertFootprint<Entry64>(64, 128);
    }

    [Fact]
    public void MpscRing_SlotOffsets_FlagAtZero_ValueAt64()
    {
        AssertSlotOffsets<long>(72, 0x1122334455667788L, 0x0102030405060708L);
        AssertSlotOffsets<Entry64>(128, new Entry64 { A = 11, B = 22 }, new Entry64 { A = 33, B = 44 });
    }

    [Fact]
    public void MpscRing_ByteRing_FlagsSitAtStride68()
    {
        const int capacity = 64;
        const int stride = 68;                 // byte stride; MpscRing_Footprint_IsCapacityTimesStride pins it
        using var ring = new MpscRing<byte>(capacity);
        for (int i = 0; i < capacity; i++)
            ring.TryPublish((byte)0xFF).Should().BeTrue();
        byte* basePtr = ring.BasePtrForTests;

        // A wrong ring stride puts the flags elsewhere, so a flag read at i * 68 fails.
        for (int i = 0; i < capacity; i++)
        {
            (*(int*)(basePtr + i * stride)).Should().Be(1, "slot {0} flag must sit at i * {1}", i, stride);
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1, Size = 3)]
    private struct Odd3
    {
        public byte A;
        public byte B;
        public byte C;
    }

    // Every one of the 64 bytes is non-zero, so a short zeroing length cannot pass.
    private static Entry64 FilledEntry()
    {
        Entry64 e = default;
        new Span<byte>(&e, sizeof(Entry64)).Fill(0xAB);
        return e;
    }

    private static ReadOnlySpan<byte> Bytes(in Entry64 e) => MemoryMarshal.AsBytes(new ReadOnlySpan<Entry64>(in e));

    // Entry64 slot: 128 B stride, payload at offset 64.
    private static ReadOnlySpan<byte> Payload(byte* basePtr, int slot) => new(basePtr + slot * 128 + 64, sizeof(Entry64));

    private static void AssertSlotOffsets<T>(int stride, T first, T second) where T : unmanaged
    {
        using var ring = new MpscRing<T>(4);
        ring.TryPublish(first).Should().BeTrue();
        ring.TryPublish(second).Should().BeTrue();
        byte* basePtr = ring.BasePtrForTests;

        (*(int*)basePtr).Should().Be(1);
        (*(T*)(basePtr + 64)).Should().Be(first);
        (*(int*)(basePtr + stride)).Should().Be(1);
        (*(T*)(basePtr + stride + 64)).Should().Be(second);
        (*(int*)(basePtr + 2 * stride)).Should().Be(0);
    }

    private static void AssertFootprint<T>(int capacity, int stride) where T : unmanaged
    {
        long before = NativeBuffer.BytesOutstanding;

        using (new MpscRing<T>(capacity))
            (NativeBuffer.BytesOutstanding - before).Should().Be((long)capacity * stride);

        (NativeBuffer.BytesOutstanding - before).Should().Be(0);
    }
}
