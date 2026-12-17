// Goldens: literals copied verbatim from Wave 30597275
// src/tests/Wave.MarketQuant.Tests/Runtime/FixedPointTests.cs.
// Int128-path rows: computed by running Wave 30597275 src/libs/Wave.MarketQuant/Runtime/FixedPoint.cs.
using System;
using FluentAssertions;
using Prim.Numerics;
using Xunit;

namespace Prim.Tests.Numerics;

public sealed class FixedPointTests
{
    [Theory]
    [InlineData(0, 1L)]
    [InlineData(1, 10L)]
    [InlineData(2, 100L)]
    [InlineData(4, 10_000L)]
    [InlineData(6, 1_000_000L)]
    [InlineData(8, 100_000_000L)]
    [InlineData(10, 10_000_000_000L)]
    [InlineData(17, 100_000_000_000_000_000L)]
    public void FixedPoint_MatchesWaveGoldens_ScaleOf(byte power, long expected)
    {
        FixedPoint.ScaleOf(power).Should().Be(expected);
    }

    [Fact]
    public void FixedPoint_MatchesWaveGoldens_ScaleOf_OutOfRange()
    {
        var act = () => FixedPoint.ScaleOf(18);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void FixedPoint_MatchesWaveGoldens_ScaleConstants()
    {
        FixedPoint.Scale2.Should().Be(FixedPoint.ScaleOf(2));
        FixedPoint.Scale4.Should().Be(FixedPoint.ScaleOf(4));
        FixedPoint.Scale6.Should().Be(FixedPoint.ScaleOf(6));
        FixedPoint.Scale8.Should().Be(FixedPoint.ScaleOf(8));
        FixedPoint.Scale10.Should().Be(FixedPoint.ScaleOf(10));
    }

    [Theory]
    [InlineData(100_00000000L, 200_00000000L, FixedPoint.Scale8, 20_000_00000000L)]
    [InlineData(50_00000000L, 50_00000000L, FixedPoint.Scale8, 2_500_00000000L)]
    [InlineData(1L, 1L, FixedPoint.Scale8, 0L)]
    [InlineData(50_000_000L, 1L, FixedPoint.Scale8, 1L)]
    [InlineData(100_000_00000000L, 10_00000000L, FixedPoint.Scale8, 1_000_000_00000000L)]
    [InlineData(-100_00000000L, 200_00000000L, FixedPoint.Scale8, -20_000_00000000L)]
    [InlineData(0L, 999_00000000L, FixedPoint.Scale8, 0L)]
    [InlineData(999_00000000L, 0L, FixedPoint.Scale8, 0L)]
    public void FixedPoint_MatchesWaveGoldens_Multiply(long a, long b, long scale, long expected)
    {
        FixedPoint.Multiply(a, b, scale).Should().Be(expected);
    }

    [Theory]
    [InlineData(100_00000000L, 4_00000000L, FixedPoint.Scale8, 25_00000000L)]
    [InlineData(100_00000000L, 3_00000000L, FixedPoint.Scale8, 33_33333333L)]
    [InlineData(1_00000000L, 3_00000000L, FixedPoint.Scale8, 33333333L)]
    [InlineData(12345_00000000L, 1_00000000L, FixedPoint.Scale8, 12345_00000000L)]
    public void FixedPoint_MatchesWaveGoldens_Divide(long a, long b, long scale, long expected)
    {
        FixedPoint.Divide(a, b, scale).Should().Be(expected);
    }

    [Theory]
    [InlineData(100_00000000L, FixedPoint.Scale8, 100.0)]
    [InlineData(12345_67890000L, FixedPoint.Scale8, 12345.6789)]
    [InlineData(0L, FixedPoint.Scale8, 0.0)]
    [InlineData(-50_00000000L, FixedPoint.Scale8, -50.0)]
    public void FixedPoint_MatchesWaveGoldens_ToDouble(long value, long scale, double expected)
    {
        FixedPoint.ToDouble(value, scale).Should().BeApproximately(expected, 1e-6);
    }

    [Theory]
    [InlineData(100_00000000L, 8, 100.0)]
    [InlineData(1234_5678L, 4, 1234.5678)]
    public void FixedPoint_MatchesWaveGoldens_ToDouble_DecimalPower(long value, byte power, double expected)
    {
        FixedPoint.ToDoubleByPower(value, power).Should().BeApproximately(expected, 1e-6);
    }

    [Theory]
    [InlineData(100.0, FixedPoint.Scale8, 100_00000000L)]
    [InlineData(12345.6789, FixedPoint.Scale8, 12345_67890000L)]
    [InlineData(0.0, FixedPoint.Scale8, 0L)]
    [InlineData(-50.0, FixedPoint.Scale8, -50_00000000L)]
    [InlineData(0.5, FixedPoint.Scale8, 50_000_000L)]
    public void FixedPoint_MatchesWaveGoldens_FromDouble(double value, long scale, long expected)
    {
        FixedPoint.FromDouble(value, scale).Should().Be(expected);
    }

    [Theory]
    [InlineData(100.0, 8, 100_00000000L)]
    [InlineData(1234.5678, 4, 1234_5678L)]
    public void FixedPoint_MatchesWaveGoldens_FromDouble_DecimalPower(double value, byte power, long expected)
    {
        FixedPoint.FromDoubleByPower(value, power).Should().Be(expected);
    }

    [Fact]
    public void ToDouble_IntLiteral_BindsToScaleOverload()
    {
        long value = 12345;

        FixedPoint.ToDouble(value, 100).Should().Be(value / 100d);
    }

    [Fact]
    public void FromDouble_IntLiteral_BindsToScaleOverload()
    {
        double value = 12.5;

        FixedPoint.FromDouble(value, 10).Should().Be(125L);
    }

    [Theory]
    [InlineData(false, -1L, 50_000_000L, FixedPoint.Scale8, -1L)]
    [InlineData(false, long.MaxValue, 2L, 4L, 4_611_686_018_427_387_904L)]
    [InlineData(true, -1_00000000L, 3_00000000L, FixedPoint.Scale8, -33333333L)]
    public void FixedPoint_Int128Path_MatchesWaveHarness(bool divide, long a, long b, long scale, long expected)
    {
        long actual = divide ? FixedPoint.Divide(a, b, scale) : FixedPoint.Multiply(a, b, scale);

        actual.Should().Be(expected);
    }

    // Odd-divisor midpoint guard (both paths) and negative-divisor rounding.
    [Theory]
    [InlineData(false, 1L, 1L, 3L, 0L)]
    [InlineData(false, -1L, 1L, 3L, 0L)]
    [InlineData(true, 1_00000000L, -3_00000000L, FixedPoint.Scale8, -33333333L)]
    [InlineData(true, 2_00000000L, -3_00000000L, FixedPoint.Scale8, -66666667L)]
    public void Rounding_OddOrNegativeDivisor_RoundsHalfAwayFromZero(bool divide, long a, long b, long scale, long expected)
    {
        long actual = divide ? FixedPoint.Divide(a, b, scale) : FixedPoint.Multiply(a, b, scale);

        actual.Should().Be(expected);
    }
}
