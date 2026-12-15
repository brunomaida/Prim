using System;
using FluentAssertions;
using Prim.Buffers;
using Xunit;

namespace Prim.Tests.Buffers;

public sealed unsafe class NativeBufferTests
{
    [Fact]
    public void NativeBuffer_AllocZeroedAligned_Returns64AlignedZeroedBlock()
    {
        long before = NativeBuffer.BytesOutstanding;

        byte* p = (byte*)NativeBuffer.AllocZeroedAligned(1000);
        try
        {
            ((nuint)p % 64).Should().Be(0);
            for (int i = 0; i < 1000; i++)
                p[i].Should().Be(0);
            (NativeBuffer.BytesOutstanding - before).Should().Be(1000);
        }
        finally
        {
            NativeBuffer.FreeAligned(p, 1000);
        }

        (NativeBuffer.BytesOutstanding - before).Should().Be(0);
    }

    [Fact]
    public void NativeBuffer_AllocZeroedAligned_ZeroBytes_Throws()
    {
        Action act = () => NativeBuffer.AllocZeroedAligned(0);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(8192)]
    public void NativeBuffer_AllocZeroedAligned_BadAlignment_Throws(int alignment)
    {
        Action act = () => NativeBuffer.AllocZeroedAligned(64, (nuint)alignment);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void NativeBuffer_FreeAlignedNull_LeavesBytesOutstandingUnchanged()
    {
        long before = NativeBuffer.BytesOutstanding;

        NativeBuffer.FreeAligned(null, 100);

        NativeBuffer.BytesOutstanding.Should().Be(before);
    }

    [Fact]
    public void NativeBuffer_AllocZeroedAligned_AfterDirtyFree_ReturnsZeroedBlock()
    {
        const int size = 4096;
        byte* dirty = (byte*)NativeBuffer.AllocZeroedAligned(size);
        new Span<byte>(dirty, size).Fill(0xFF);
        NativeBuffer.FreeAligned(dirty, size);

        byte* p = (byte*)NativeBuffer.AllocZeroedAligned(size);
        try
        {
            for (int i = 0; i < size; i++)
                p[i].Should().Be(0);
        }
        finally
        {
            NativeBuffer.FreeAligned(p, size);
        }
    }

    [Theory]
    [InlineData(1)]
    [InlineData(4096)]
    public void NativeBuffer_AllocZeroedAligned_BoundaryAlignment_ReturnsAlignedBlock(int alignment)
    {
        void* p = NativeBuffer.AllocZeroedAligned(64, (nuint)alignment);
        try
        {
            ((nuint)p % (nuint)alignment).Should().Be(0);
        }
        finally
        {
            NativeBuffer.FreeAligned(p, 64);
        }
    }
}
