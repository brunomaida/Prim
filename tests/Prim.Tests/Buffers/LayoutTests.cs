using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using FluentAssertions;
using Prim.Buffers;
using Prim.Sync;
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
}
