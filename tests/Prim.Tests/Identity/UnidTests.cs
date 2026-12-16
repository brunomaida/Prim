using System;
using FluentAssertions;
using Prim.Identity;
using Prim.Time;
using Xunit;

namespace Prim.Tests.Identity;

public sealed class UnidTests
{
    private const int CounterBits = 22;
    private const long CounterMask = 0x3FFFFF;

    [Fact]
    public void UnidGenerator_UsesInjectedClock()
    {
        var clock = new ManualClock();
        clock.SetUtcNanos(1_700_000_000_123_456_789);

        long first = Unid.NewId(clock).Raw;
        long second = Unid.NewId(clock).Raw;

        (first >> CounterBits).Should().Be(1_700_000_000_123);
        (second >> CounterBits).Should().Be(1_700_000_000_123);
        (second & CounterMask).Should().NotBe(first & CounterMask);
    }

    [Fact]
    public void Unid_NewId_NullClock_Throws()
    {
        Action act = () => Unid.NewId(null!);

        act.Should().Throw<ArgumentNullException>().WithParameterName("clock");
    }

    [Theory]
    [InlineData("0123456789abcdef")]
    [InlineData("0123456789ABCDEF")]
    public void Unid_ParseToString_RoundTrips(string input)
    {
        Unid id = Unid.Parse(input);

        id.Raw.Should().Be(0x0123456789ABCDEF);
        id.ToString().Should().Be("0123456789abcdef");
    }

    [Theory]
    [InlineData("")]
    [InlineData("0123456789abcde")]
    [InlineData("0123456789abcdef0")]
    [InlineData("0123456789abcdeg")]
    public void Unid_TryParse_BadInput_ReturnsFalse(string input)
    {
        Unid.TryParse(input, out Unid id).Should().BeFalse();
        id.Should().Be(Unid.Empty);
    }

    [Fact]
    public void Unid_CompareTo_IsUnsigned()
    {
        new Unid(-1).CompareTo(new Unid(1)).Should().BePositive();
    }
}
