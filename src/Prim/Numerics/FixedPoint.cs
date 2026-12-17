using System;
using System.Runtime.CompilerServices;

namespace Prim.Numerics;

/// <summary>
/// Fixed-point arithmetic helpers over <see langword="long"/> values.
/// </summary>
/// <remarks>
/// A fixed-point value is a <see langword="long"/> integer holding the real value times a scale factor.
/// Scale factor is <c>10^N</c>; e.g., <see cref="Scale8"/> keeps 8 decimal places.
/// <c>double</c> conversions are provided for display/output only — never use them on the hot path.
/// </remarks>
public static class FixedPoint
{
    /// <summary>Scale factor 10^2 = 100.</summary>
    public const long Scale2 = 100L;

    /// <summary>Scale factor 10^4 = 10,000.</summary>
    public const long Scale4 = 10_000L;

    /// <summary>Scale factor 10^6 = 1,000,000.</summary>
    public const long Scale6 = 1_000_000L;

    /// <summary>Scale factor 10^8 = 100,000,000.</summary>
    public const long Scale8 = 100_000_000L;

    /// <summary>Scale factor 10^10 = 10,000,000,000.</summary>
    public const long Scale10 = 10_000_000_000L;

    private static readonly long[] _powerOf10 =
    [
        1L,                    // 10^0
        10L,                   // 10^1
        100L,                  // 10^2
        1_000L,                // 10^3
        10_000L,               // 10^4
        100_000L,              // 10^5
        1_000_000L,            // 10^6
        10_000_000L,           // 10^7
        100_000_000L,          // 10^8
        1_000_000_000L,        // 10^9
        10_000_000_000L,       // 10^10
        100_000_000_000L,      // 10^11
        1_000_000_000_000L,    // 10^12
        10_000_000_000_000L,   // 10^13
        100_000_000_000_000L,  // 10^14
        1_000_000_000_000_000L,// 10^15
        10_000_000_000_000_000L,// 10^16
        100_000_000_000_000_000L,// 10^17
    ];

    /// <summary>Returns 10^<paramref name="decimalPower"/>.</summary>
    /// <param name="decimalPower">Exponent in [0, 17].</param>
    /// <exception cref="ArgumentOutOfRangeException">When <paramref name="decimalPower"/> &gt; 17.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long ScaleOf(byte decimalPower)
    {
        if (decimalPower >= (uint)_powerOf10.Length)
            ThrowOutOfRange(decimalPower);
        return _powerOf10[decimalPower];
    }

    /// <summary>
    /// Multiplies two fixed-point values: <c>(a × b) / scale</c>, with midpoint rounding.
    /// Uses 128-bit arithmetic for the intermediate product.
    /// </summary>
    /// <param name="a">First fixed-point operand.</param>
    /// <param name="b">Second fixed-point operand.</param>
    /// <param name="scale">Divisor (e.g. <see cref="Scale8"/>).</param>
    /// <returns>Fixed-point result scaled by <paramref name="scale"/>.</returns>
    /// <exception cref="DivideByZeroException"><paramref name="scale"/> is zero.</exception>
    /// <remarks>The result is truncated to 64 bits when the <see cref="Int128"/> quotient does not fit in <see langword="long"/>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long Multiply(long a, long b, long scale)
    {
        long high = Math.BigMul(a, b, out long low); // BigMul returns high; sets out=low
        return DivRem128(high, low, scale);
    }

    /// <summary>
    /// Divides two fixed-point values: <c>(a × scale) / b</c>, with midpoint rounding.
    /// </summary>
    /// <param name="a">Numerator fixed-point operand.</param>
    /// <param name="b">Denominator (must not be zero).</param>
    /// <param name="scale">Multiplier applied to <paramref name="a"/> before division.</param>
    /// <returns>Fixed-point result.</returns>
    /// <exception cref="DivideByZeroException"><paramref name="b"/> is zero.</exception>
    /// <remarks>The result is truncated to 64 bits when the <see cref="Int128"/> quotient does not fit in <see langword="long"/>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long Divide(long a, long b, long scale)
    {
        long high = Math.BigMul(a, scale, out long low); // BigMul returns high; sets out=low
        return DivRem128(high, low, b);
    }

    /// <summary>Converts a fixed-point value to <see langword="double"/> for display purposes.</summary>
    /// <param name="value">Fixed-point value.</param>
    /// <param name="scale">Scale factor, not a decimal power (e.g. <see cref="Scale8"/>).</param>
    /// <returns>Floating-point representation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double ToDouble(long value, long scale) => (double)value / scale;

    /// <summary>Converts a fixed-point value to <see langword="double"/> using a decimal-power scale.</summary>
    /// <param name="value">Fixed-point value.</param>
    /// <param name="decimalPower">Exponent in [0, 17].</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double ToDoubleByPower(long value, byte decimalPower) => (double)value / ScaleOf(decimalPower);

    /// <summary>
    /// Converts a <see langword="double"/> to fixed-point using midpoint rounding.
    /// </summary>
    /// <param name="value">Floating-point value.</param>
    /// <param name="scale">Scale factor, not a decimal power (e.g. <see cref="Scale8"/>).</param>
    /// <returns>Fixed-point representation.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long FromDouble(double value, long scale) =>
        (long)Math.Round(value * scale, MidpointRounding.AwayFromZero);

    /// <summary>
    /// Converts a <see langword="double"/> to fixed-point using a decimal-power scale.
    /// </summary>
    /// <param name="value">Floating-point value.</param>
    /// <param name="decimalPower">Exponent in [0, 17].</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static long FromDoubleByPower(double value, byte decimalPower) =>
        FromDouble(value, ScaleOf(decimalPower));

    // 128-bit signed divide with midpoint rounding: (high:low) / divisor
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static long DivRem128(long high, long low, long divisor)
    {
        // Fast path: product fits in non-negative 64 bits (most common case for market data).
        if (high == 0 && low >= 0 && divisor > 0)
        {
            long q = Math.DivRem(low, divisor, out long r);
            long halfD = divisor >> 1;
            // Round half-up: r > half, or r == half and divisor is even (exact half)
            return (r > halfD || (r == halfD && (divisor & 1) == 0)) ? q + 1 : q;
        }

        // General case: use Int128 arithmetic to handle negatives and large products.
        Int128 product = ((Int128)high << 64) | (ulong)low;
        Int128 q128 = product / (Int128)divisor;
        Int128 r128 = product % (Int128)divisor;

        // Round half away from zero.
        Int128 absR = Int128.Abs(r128);
        Int128 absD = Int128.Abs((Int128)divisor);
        Int128 halfD128 = absD >> 1;
        if (absR > halfD128 || (absR == halfD128 && (absD & 1) == 0))
            q128 += ((product < 0) != (divisor < 0)) ? Int128.NegativeOne : Int128.One;

        return (long)q128;
    }

    private static void ThrowOutOfRange(byte decimalPower) =>
        throw new ArgumentOutOfRangeException(nameof(decimalPower),
            $"decimalPower must be in [0, 17]; got {decimalPower}.");
}
