using System.Runtime.CompilerServices;

namespace SilverBullet.Extras;

/// <summary>
/// Provides static bit manipulation helpers for <see cref="uint"/> and <see cref="ulong"/> values.
/// </summary>
/// <remarks>
/// Mirrors System.Numerics.BitOperations except for checked RoundUpToPowerOf2 (zero maps to one; overflow throws).
/// All members are pure, allocation-free, and thread-safe.
/// </remarks>
public static class BitOperations
{
    #region Constants
    /// <summary>
    /// The De Bruijn multiplier used for 32-bit trailing zero lookup.
    /// </summary>
    private const uint DeBruijn32Multiplier = 0x077CB531U;

    /// <summary>
    /// The largest power of two representable as a <see cref="uint"/>.
    /// </summary>
    private const uint MaxPowerOf2UInt32 = 1U << 31;

    /// <summary>
    /// The largest power of two representable as a <see cref="ulong"/>.
    /// </summary>
    private const ulong MaxPowerOf2UInt64 = 1UL << 63;
    #endregion

    #region Fields
    /// <summary>
    /// Maps the De Bruijn index of an isolated bit to its bit position.
    /// </summary>
    private static readonly byte[] DeBruijn32Table =
    {
        0, 1, 28, 2, 29, 14, 24, 3,
        30, 22, 20, 15, 25, 17, 4, 8,
        31, 27, 13, 23, 21, 19, 16, 7,
        26, 12, 18, 6, 11, 5, 10, 9
    };
    #endregion

    #region Methods
    // --- Population Count ---

    /// <summary>
    /// Counts the bits set to 1 in a 32-bit value.
    /// </summary>
    /// <param name="value">The value to inspect. Any <see cref="uint"/> is valid.</param>
    /// <returns>The number of set bits, from 0 to 32.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int PopCount(uint value)
    {
        value -= (value >> 1) & 0x55555555U;
        value = (value & 0x33333333U) + ((value >> 2) & 0x33333333U);
        value = (value + (value >> 4)) & 0x0F0F0F0FU;
        return (int)((value * 0x01010101U) >> 24);
    }

    /// <summary>
    /// Counts the bits set to 1 in a 64-bit value.
    /// </summary>
    /// <param name="value">The value to inspect. Any <see cref="ulong"/> is valid.</param>
    /// <returns>The number of set bits, from 0 to 64.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int PopCount(ulong value)
    {
        value -= (value >> 1) & 0x5555555555555555UL;
        value = (value & 0x3333333333333333UL) + ((value >> 2) & 0x3333333333333333UL);
        value = (value + (value >> 4)) & 0x0F0F0F0F0F0F0F0FUL;
        return (int)((value * 0x0101010101010101UL) >> 56);
    }

    // --- Trailing Zero Count ---

    /// <summary>
    /// Counts the consecutive zero bits from the least significant bit.
    /// </summary>
    /// <param name="value">The value to inspect. Any <see cref="uint"/> is valid.</param>
    /// <returns>The index of the lowest set bit, or 32 if <paramref name="value"/> is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int TrailingZeroCount(uint value)
    {
        if (value == 0)
        {
            return 32;
        }

        // The De Bruijn lookup is only unique for a single set bit, so the lowest bit is isolated first.
        var isolated = unchecked(value & (0U - value));
        return DeBruijn32Table[unchecked(isolated * DeBruijn32Multiplier) >> 27];
    }

    /// <summary>
    /// Counts the consecutive zero bits from the least significant bit.
    /// </summary>
    /// <param name="value">The value to inspect. Any <see cref="ulong"/> is valid.</param>
    /// <returns>The index of the lowest set bit, or 64 if <paramref name="value"/> is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int TrailingZeroCount(ulong value)
    {
        var low = (uint)value;
        if (low != 0)
        {
            return TrailingZeroCount(low);
        }

        var high = (uint)(value >> 32);
        return high == 0 ? 64 : 32 + TrailingZeroCount(high);
    }

    // --- Leading Zero Count ---

    /// <summary>
    /// Counts the consecutive zero bits from the most significant bit.
    /// </summary>
    /// <param name="value">The value to inspect. Any <see cref="uint"/> is valid.</param>
    /// <returns>The number of leading zero bits, from 0 to 32. Returns 32 if <paramref name="value"/> is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int LeadingZeroCount(uint value)
    {
        // Smearing the highest set bit into all lower positions turns the bit length into a population count.
        value |= value >> 1;
        value |= value >> 2;
        value |= value >> 4;
        value |= value >> 8;
        value |= value >> 16;
        return 32 - PopCount(value);
    }

    /// <summary>
    /// Counts the consecutive zero bits from the most significant bit.
    /// </summary>
    /// <param name="value">The value to inspect. Any <see cref="ulong"/> is valid.</param>
    /// <returns>The number of leading zero bits, from 0 to 64. Returns 64 if <paramref name="value"/> is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int LeadingZeroCount(ulong value)
    {
        value |= value >> 1;
        value |= value >> 2;
        value |= value >> 4;
        value |= value >> 8;
        value |= value >> 16;
        value |= value >> 32;
        return 64 - PopCount(value);
    }

    // --- Logarithms ---

    /// <summary>
    /// Returns the integer part of the base-2 logarithm of a 32-bit value.
    /// </summary>
    /// <param name="value">The value to evaluate. Must not be zero for a meaningful result.</param>
    /// <returns>The index of the highest set bit, from 0 to 31. Returns 0 if <paramref name="value"/> is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Log2(uint value)
    {
        // Setting bit 0 keeps the zero input at 0 instead of producing an undefined result.
        return 31 - LeadingZeroCount(value | 1U);
    }

    /// <summary>
    /// Returns the integer part of the base-2 logarithm of a 64-bit value.
    /// </summary>
    /// <param name="value">The value to evaluate. Must not be zero for a meaningful result.</param>
    /// <returns>The index of the highest set bit, from 0 to 63. Returns 0 if <paramref name="value"/> is zero.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int Log2(ulong value)
    {
        return 63 - LeadingZeroCount(value | 1UL);
    }

    // --- Power of Two ---

    /// <summary>
    /// Determines whether a 32-bit value is a power of two.
    /// </summary>
    /// <param name="value">The value to test. Any <see cref="uint"/> is valid.</param>
    /// <returns><c>true</c> if exactly one bit is set; otherwise, <c>false</c>. Zero returns <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsPow2(uint value)
    {
        return value != 0 && (value & (value - 1)) == 0;
    }

    /// <summary>
    /// Determines whether a 64-bit value is a power of two.
    /// </summary>
    /// <param name="value">The value to test. Any <see cref="ulong"/> is valid.</param>
    /// <returns><c>true</c> if exactly one bit is set; otherwise, <c>false</c>. Zero returns <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsPow2(ulong value)
    {
        return value != 0 && (value & (value - 1)) == 0;
    }

    /// <summary>
    /// Rounds a 32-bit value up to the nearest power of two.
    /// </summary>
    /// <param name="value">The value to round. Zero and one both return 1.</param>
    /// <returns>The smallest power of two greater than or equal to <paramref name="value"/>.</returns>
    /// <exception cref="OverflowException">
    /// Thrown when <paramref name="value"/> is greater than 2<sup>31</sup>, because the result is not representable as a <see cref="uint"/>.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint RoundUpToPowerOf2(uint value)
    {
        if (value <= 1)
        {
            return 1;
        }

        ThrowHelper.ThrowIfOverflow(value > MaxPowerOf2UInt32, "The rounded value exceeds the largest power of two that fits in a UInt32.");

        return 1U << (32 - LeadingZeroCount(value - 1));
    }

    /// <summary>
    /// Rounds a 64-bit value up to the nearest power of two.
    /// </summary>
    /// <param name="value">The value to round. Zero and one both return 1.</param>
    /// <returns>The smallest power of two greater than or equal to <paramref name="value"/>.</returns>
    /// <exception cref="OverflowException">
    /// Thrown when <paramref name="value"/> is greater than 2<sup>63</sup>, because the result is not representable as a <see cref="ulong"/>.
    /// </exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong RoundUpToPowerOf2(ulong value)
    {
        if (value <= 1)
        {
            return 1;
        }

        ThrowHelper.ThrowIfOverflow(value > MaxPowerOf2UInt64, "The rounded value exceeds the largest power of two that fits in a UInt64.");

        return 1UL << (64 - LeadingZeroCount(value - 1));
    }

    // --- Rotation ---

    /// <summary>
    /// Rotates the bits of a 32-bit value to the left.
    /// </summary>
    /// <param name="value">The value to rotate.</param>
    /// <param name="offset">The bit positions to rotate. Any <see cref="int"/> is valid; values are reduced modulo 32, and negative values rotate right.</param>
    /// <returns>The rotated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint RotateLeft(uint value, int offset)
    {
        var shift = offset & 31;
        return shift == 0 ? value : (value << shift) | (value >> (32 - shift));
    }

    /// <summary>
    /// Rotates the bits of a 64-bit value to the left.
    /// </summary>
    /// <param name="value">The value to rotate.</param>
    /// <param name="offset">The bit positions to rotate. Any <see cref="int"/> is valid; values are reduced modulo 64, and negative values rotate right.</param>
    /// <returns>The rotated value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong RotateLeft(ulong value, int offset)
    {
        var shift = offset & 63;
        return shift == 0 ? value : (value << shift) | (value >> (64 - shift));
    }

    /// <summary>
    /// Rotates the bits of a 32-bit value to the right.
    /// </summary>
    /// <param name="value">The value to rotate.</param>
    /// <param name="offset">The bit positions to rotate. Any <see cref="int"/> is valid; negative values rotate left.</param>
    /// <returns>The rotated value.</returns>
    /// <remarks>An offset of <see cref="int.MinValue"/> is negated with wraparound, which yields the same result as rotating by 0 modulo 32.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static uint RotateRight(uint value, int offset)
    {
        return RotateLeft(value, -offset);
    }

    /// <summary>
    /// Rotates the bits of a 64-bit value to the right.
    /// </summary>
    /// <param name="value">The value to rotate.</param>
    /// <param name="offset">The bit positions to rotate. Any <see cref="int"/> is valid; negative values rotate left.</param>
    /// <returns>The rotated value.</returns>
    /// <remarks>An offset of <see cref="int.MinValue"/> is negated with wraparound, which yields the same result as rotating by 0 modulo 64.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static ulong RotateRight(ulong value, int offset)
    {
        return RotateLeft(value, -offset);
    }
    #endregion
}
