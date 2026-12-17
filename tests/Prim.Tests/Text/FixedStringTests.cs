using System;
using FluentAssertions;
using Prim.Text;
using Xunit;

namespace Prim.Tests.Text;

public sealed class FixedStringTests
{
    private const string Source40 = "0123456789012345678901234567890123456789";

    [Fact]
    public void FixedString16_Write_Shorter_ReturnsLengthAndClearsTail()
    {
        var value = new FixedString16();
        value.Write("ABCDEFGHIJ");

        int written = value.Write("XY");

        written.Should().Be(2);
        value.Length.Should().Be(2);
        value.AsSpan().ToString().Should().Be("XY");
        for (var i = 2; i < FixedString16.Capacity; i++)
            value[i].Should().Be('\0');
    }

    [Fact]
    public void FixedString16_Write_Longer_TruncatesAtCapacity()
    {
        var value = new FixedString16();

        int written = value.Write(Source40);

        written.Should().Be(FixedString16.Capacity);
        value.Length.Should().Be(FixedString16.Capacity);
        value.AsSpan().ToString().Should().Be(Source40.Substring(0, FixedString16.Capacity));
    }

    [Fact]
    public void FixedString16_Length_Empty_IsZero()
    {
        var value = new FixedString16();

        value.Length.Should().Be(0);
        value.AsSpan().IsEmpty.Should().BeTrue();
    }

    [Fact]
    public void FixedString16_Length_Full_IsCapacity()
    {
        var value = new FixedString16();
        value.Write(new string('A', FixedString16.Capacity));

        value.Length.Should().Be(FixedString16.Capacity);
    }

    [Fact]
    public void FixedString16_Equals_SameContent_True_DifferentContent_False()
    {
        var a = new FixedString16();
        var same = new FixedString16();
        var different = new FixedString16();
        a.Write("ACCOUNT-1");
        same.Write("ACCOUNT-1");
        different.Write("ACCOUNT-2");

        a.Equals(same).Should().BeTrue();
        a.Equals((object)same).Should().BeTrue();
        (a == same).Should().BeTrue();
        (a != same).Should().BeFalse();
        a.GetHashCode().Should().Be(same.GetHashCode());
        a.Equals(different).Should().BeFalse();
        (a == different).Should().BeFalse();
        (a != different).Should().BeTrue();
    }

    [Fact]
    public void FixedString16_ToString_ReturnsSignificantChars()
    {
        var value = new FixedString16();
        value.Write("PETR4");

        value.ToString().Should().Be("PETR4");
    }

    [Fact]
    public void FixedString16_Equals_ComparesAllChars_TailMustBeZero()
    {
        var a = new FixedString16();
        a.Write("AB");
        var b = a;
        b[5] = 'Z';

        a.Equals(b).Should().BeFalse();
        b.ToString().Should().Be(a.ToString());
        b.Length.Should().Be(a.Length);
    }

    [Fact]
    public void FixedString16_Write_EmbeddedNul_EqualsDiffersWhileLengthStringHashMatch()
    {
        var embedded = new FixedString16();
        var plain = new FixedString16();
        embedded.Write("AB\0CD");
        plain.Write("AB");

        embedded.Equals(plain).Should().BeFalse();
        embedded.Length.Should().Be(plain.Length);
        embedded.ToString().Should().Be(plain.ToString());
        embedded.GetHashCode().Should().Be(plain.GetHashCode());
    }

    [Fact]
    public void FixedString32_Write_Shorter_ReturnsLengthAndClearsTail()
    {
        var value = new FixedString32();
        value.Write("ABCDEFGHIJ");

        int written = value.Write("XY");

        written.Should().Be(2);
        value.Length.Should().Be(2);
        value.AsSpan().ToString().Should().Be("XY");
        for (var i = 2; i < FixedString32.Capacity; i++)
            value[i].Should().Be('\0');
    }

    [Fact]
    public void FixedString32_Write_Longer_TruncatesAtCapacity()
    {
        var value = new FixedString32();

        int written = value.Write(Source40);

        written.Should().Be(FixedString32.Capacity);
        value.Length.Should().Be(FixedString32.Capacity);
        value.AsSpan().ToString().Should().Be(Source40.Substring(0, FixedString32.Capacity));
    }

    [Fact]
    public void FixedString32_Length_Empty_IsZero()
    {
        var value = new FixedString32();

        value.Length.Should().Be(0);
        value.AsSpan().IsEmpty.Should().BeTrue();
    }

    [Fact]
    public void FixedString32_Length_Full_IsCapacity()
    {
        var value = new FixedString32();
        value.Write(new string('A', FixedString32.Capacity));

        value.Length.Should().Be(FixedString32.Capacity);
    }

    [Fact]
    public void FixedString32_Equals_SameContent_True_DifferentContent_False()
    {
        var a = new FixedString32();
        var same = new FixedString32();
        var different = new FixedString32();
        a.Write("ACCOUNT-1");
        same.Write("ACCOUNT-1");
        different.Write("ACCOUNT-2");

        a.Equals(same).Should().BeTrue();
        a.Equals((object)same).Should().BeTrue();
        (a == same).Should().BeTrue();
        (a != same).Should().BeFalse();
        a.GetHashCode().Should().Be(same.GetHashCode());
        a.Equals(different).Should().BeFalse();
        (a == different).Should().BeFalse();
        (a != different).Should().BeTrue();
    }

    [Fact]
    public void FixedString32_ToString_ReturnsSignificantChars()
    {
        var value = new FixedString32();
        value.Write("PETR4");

        value.ToString().Should().Be("PETR4");
    }

    [Fact]
    public void FixedString32_Equals_ComparesAllChars_TailMustBeZero()
    {
        var a = new FixedString32();
        a.Write("AB");
        var b = a;
        b[5] = 'Z';

        a.Equals(b).Should().BeFalse();
        b.ToString().Should().Be(a.ToString());
        b.Length.Should().Be(a.Length);
    }

    [Fact]
    public void FixedString32_Write_EmbeddedNul_EqualsDiffersWhileLengthStringHashMatch()
    {
        var embedded = new FixedString32();
        var plain = new FixedString32();
        embedded.Write("AB\0CD");
        plain.Write("AB");

        embedded.Equals(plain).Should().BeFalse();
        embedded.Length.Should().Be(plain.Length);
        embedded.ToString().Should().Be(plain.ToString());
        embedded.GetHashCode().Should().Be(plain.GetHashCode());
    }

    [Fact]
    public void FixedString16_AsSpan_InReceiver_AliasesInstance()
    {
        var value = new FixedString16();
        value.Write("AAAA");

        ReadAfterRewrite(in value, ref value).Should().Be("BBBB");
    }

    private static string ReadAfterRewrite(in FixedString16 view, ref FixedString16 original)
    {
        ReadOnlySpan<char> span = view.AsSpan();
        original.Write("BBBB");
        return span.ToString();
    }

    [Fact]
    public void FixedString32_AsSpan_InReceiver_AliasesInstance()
    {
        var value = new FixedString32();
        value.Write("AAAA");

        ReadAfterRewrite(in value, ref value).Should().Be("BBBB");
    }

    private static string ReadAfterRewrite(in FixedString32 view, ref FixedString32 original)
    {
        ReadOnlySpan<char> span = view.AsSpan();
        original.Write("BBBB");
        return span.ToString();
    }
}
