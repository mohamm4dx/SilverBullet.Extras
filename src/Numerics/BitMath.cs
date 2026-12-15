namespace SilverBullet.Extras;

/// <summary>
/// Provides mathematical utility methods for bitwise operations.
/// </summary>
public static class BitMath
{
    #region Methods
    /// <summary>
    /// Counts the number of leading zeros in the specified integer value.
    /// </summary>
    /// <param name="value">The integer value to analyze.</param>
    /// <returns>The count of consecutive leading zeros in the integer value.</returns>
    public static int CountLeadingZeros(int value)
    {
        return BitOperations.LeadingZeroCount(unchecked((uint)value));
    }

    /// <summary>
    /// Determines whether the specified value is a positive power of two.
    /// </summary>
    /// <param name="value">The integer value to check.</param>
    /// <returns><c>true</c> if the value is a positive power of two; otherwise, <c>false</c>.</returns>
    public static bool IsPositivePowerOf2(int value)
    {
        return 0 < value && 0 == (value & (value - 1));
    }

    /// <summary>
    /// Reverses the bits of the specified byte value.
    /// </summary>
    /// <param name="value">The byte value to reverse.</param>
    /// <returns>A byte with bits reversed.</returns>
    public static byte ReverseBits(byte value)
    {
        return (byte)((((ulong)value * 0x80200802) & 0x884422110) * 0x101010101 >> 32);
    }

    /// <summary>
    /// Shifts the specified byte value left by a specified number of bits.
    /// If the number of bits is negative, it shifts right; a shift of 8 or more bits in either direction returns 0.
    /// </summary>
    /// <param name="value">The byte value to shift.</param>
    /// <param name="bits">The number of bits to shift. Positive for left shift, negative for right shift.</param>
    /// <returns>The shifted byte value.</returns>
    public static byte ShiftLeft(byte value, int bits)
    {
        // C# masks int shift counts to 5 bits, so out-of-range counts must be handled before shifting.
        if (bits >= 8 || bits <= -8)
        {
            return 0;
        }

        return (byte)(bits > 0 ? value << bits : value >> (-bits));
    }

    /// <summary>
    /// Shifts the specified byte value right by a specified number of bits.
    /// </summary>
    /// <param name="value">The byte value to shift.</param>
    /// <param name="bits">The number of bits to shift.</param>
    /// <returns>The shifted byte value.</returns>
    public static byte ShiftRight(byte value, int bits)
    {
        return ShiftLeft(value, -bits);
    }

    /// <summary>
    /// Swaps the values of two variables of the same type.
    /// </summary>
    /// <typeparam name="T">The type of the variables.</typeparam>
    /// <param name="left">The first variable to swap.</param>
    /// <param name="right">The second variable to swap.</param>
    public static void Swap<T>(ref T left, ref T right)
    {
        T temp = right;
        right = left;
        left = temp;
    }
    #endregion
}
