using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FluentAssertions;
using Prim.Buffers;
using Prim.Identity;
using Prim.Sync;
using Prim.Text;
using Xunit;

namespace Prim.Tests.Buffers;

public sealed class LayoutTests
{
    [Fact]
    [Trait("Category", "Architecture")]
    public void A8_PaddedLong_Is128Bytes_ValueAt64()
    {
        Unsafe.SizeOf<PaddedLong>().Should().Be(128);
        Marshal.OffsetOf<PaddedLong>(nameof(PaddedLong.Value)).ToInt32().Should().Be(64);
    }

    [Fact]
    [Trait("Category", "Architecture")]
    public void A8_SeqLock_Is128Bytes()
    {
        Unsafe.SizeOf<SeqLock>().Should().Be(128);
        Marshal.OffsetOf<SeqLock>("_sequence").ToInt32().Should().Be(64);
    }

    [Fact]
    public void SpscRing_ObjectSize_MatchesRelayRing()
    {
        new SpscRing<long>(8).Dispose(); // JIT and type loading allocate outside the measured window

        long before = GC.GetAllocatedBytesForCurrentThread();
        var ring = new SpscRing<long>(8);
        long size = GC.GetAllocatedBytesForCurrentThread() - before;
        ring.Dispose();

        // x64: 16 B header and method table + 4 PaddedLong (512 B) + scalars padded to 24 B, as Relay v1.2.0 SpscRingBuffer
        size.Should().Be(552);
    }

    [Fact]
    [Trait("Category", "Architecture")]
    public void A8_FixedString16_Is32Bytes() => Unsafe.SizeOf<FixedString16>().Should().Be(32);

    [Fact]
    [Trait("Category", "Architecture")]
    public void A8_FixedString32_Is64Bytes() => Unsafe.SizeOf<FixedString32>().Should().Be(64);

    [Fact]
    [Trait("Category", "Architecture")]
    public void A8_Unid_Is8Bytes()
    {
        Unsafe.SizeOf<Unid>().Should().Be(8);
    }
}
