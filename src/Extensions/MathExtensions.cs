namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for mathematical operations, including clamping, modulus calculation, and random number generation.
/// </summary>
public static class MathExtensions
{
    #region Methods
    /// <summary>
    /// Clamps the <paramref name="value"/> to the range [<paramref name="min"/>, <paramref name="max"/>].
    /// </summary>
    /// <typeparam name="T">The type of the value to clamp.</typeparam>
    /// <param name="value">The value to clamp.</param>
    /// <param name="min">The lower bound of the clamped value.</param>
    /// <param name="max">The upper bound of the clamped value.</param>
    /// <returns>
    /// The nearest value of <paramref name="value"/> in the range [<paramref name="min"/>, <paramref name="max"/>].
    /// </returns>
    public static T Clamp<T>(this T value, T min, T max)
        where T : IComparable<T>
    {
        return value.CompareTo(min) < 0 ? min : value.CompareTo(max) > 0 ? max : value;
    }

    /// <summary>
    /// Calculates the arithmetic modulus of <paramref name="n"/> modulo <paramref name="m"/>.
    /// </summary>
    /// <typeparam name="T">The type of the values.</typeparam>
    /// <param name="n">The value to compute the modulus of.</param>
    /// <param name="m">The modulus.</param>
    /// <returns>
    /// The value <c>r</c> such that <c><paramref name="n"/> = q*m + r</c> for some integral <c>q</c>,
    /// where <c>r</c> is non-negative when <paramref name="m"/> is positive.
    /// </returns>
    /// <remarks>
    /// Uses <c>dynamic</c> dispatch, so the operators are resolved at runtime.
    /// </remarks>
    public static T Mod<T>(this T n, T m)
        where T : IComparable<T>
    {
        dynamic dn = n;
        dynamic dm = m;
        dynamic dr = dn % dm;

        return dr < 0 ? dr + dm : dr;
    }

    /// <summary>
    /// Generates a random decimal value between the specified minimum and maximum values.
    /// </summary>
    /// <param name="rand">The random number generator instance.</param>
    /// <param name="minimum">The inclusive lower bound.</param>
    /// <param name="maximum">The inclusive upper bound.</param>
    /// <returns>A random decimal number in the range [<paramref name="minimum"/>, <paramref name="maximum"/>].</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rand"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="minimum"/> is greater than <paramref name="maximum"/>.</exception>
    public static decimal NextDecimal(this Random rand, decimal minimum, decimal maximum)
    {
        ThrowHelper.ThrowIfNull(rand, nameof(rand));
        ThrowHelper.ThrowIfOutOfRange(minimum > maximum, "Minimum must be less than or equal to maximum.", nameof(minimum));

        // A 53-bit integer divided by 2^53 is exact in decimal and always below 1.
        // Convert.ToDecimal(double) is avoided because it rounds values near 1 up to 1.
        const ulong fractionBits = 1UL << 53;
        decimal fraction = (decimal)NextUInt64Below(rand, fractionBits) / 9007199254740992m;

        decimal result = minimum + fraction * (maximum - minimum);

        // Guard against decimal rounding pushing the result past the upper bound.
        return result > maximum ? maximum : result;
    }

    /// <summary>
    /// Rounds a decimal value to the specified number of decimal places and then converts the result to an integer.
    /// </summary>
    /// <param name="value">The decimal number to be rounded and converted.</param>
    /// <param name="decimals">The number of decimal places to round to (default is 2).</param>
    /// <param name="mode">The method of rounding to use (default is AwayFromZero).</param>
    /// <returns>The rounded value converted to an <see cref="int"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="decimals"/> is outside 0 to 28.</exception>
    /// <exception cref="OverflowException">The rounded value is outside the range of <see cref="int"/>.</exception>
    public static int RoundToInt(this decimal value, int decimals = 2, MidpointRounding mode = MidpointRounding.AwayFromZero)
    {
        return Convert.ToInt32(Math.Round(value, decimals, mode));
    }

    /// <summary>
    /// Generates a random long integer between the specified minimum (inclusive) and maximum (exclusive) values.
    /// Every value in the range is equally likely, including ranges wider than <see cref="long.MaxValue"/>.
    /// </summary>
    /// <param name="rand">An instance of <see cref="Random"/> used to generate random numbers.</param>
    /// <param name="minimum">The minimum value (inclusive) for the random long integer.</param>
    /// <param name="maximum">The maximum value (exclusive) for the random long integer.</param>
    /// <returns>A randomly generated long integer within the specified range.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rand"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="minimum"/> is greater than or equal to <paramref name="maximum"/>.</exception>
    public static long NextLong(this Random rand, long minimum, long maximum)
    {
        ThrowHelper.ThrowIfNull(rand, nameof(rand));
        ThrowHelper.ThrowIfOutOfRange(minimum >= maximum, "Min must be less than max.", nameof(minimum));

        // Unsigned subtraction gives the correct range even when it exceeds long.MaxValue.
        ulong range = unchecked((ulong)maximum - (ulong)minimum);
        ulong offset = NextUInt64Below(rand, range);

        return unchecked(minimum + (long)offset);
    }

    /// <summary>
    /// Generates a random unsigned long integer between the specified minimum (inclusive) and maximum (exclusive) values.
    /// Every value in the range is equally likely.
    /// </summary>
    /// <param name="rand">An instance of <see cref="Random"/> used to generate random numbers.</param>
    /// <param name="minimum">The minimum value (inclusive) for the random ulong integer.</param>
    /// <param name="maximum">The maximum value (exclusive) for the random ulong integer.</param>
    /// <returns>A randomly generated ulong integer within the specified range.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="rand"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="minimum"/> is greater than or equal to <paramref name="maximum"/>.</exception>
    public static ulong NextULong(this Random rand, ulong minimum, ulong maximum)
    {
        ThrowHelper.ThrowIfNull(rand, nameof(rand));
        ThrowHelper.ThrowIfOutOfRange(minimum >= maximum, "Min must be less than max.", nameof(minimum));

        return minimum + NextUInt64Below(rand, maximum - minimum);
    }

    /// <summary>
    /// Returns a uniformly distributed random value in [0, <paramref name="bound"/>) using rejection sampling,
    /// so the result is not biased by the modulo operation.
    /// </summary>
    /// <param name="rand">The random number generator.</param>
    /// <param name="bound">The exclusive upper bound. Must be greater than zero.</param>
    /// <returns>A value in [0, <paramref name="bound"/>).</returns>
    private static ulong NextUInt64Below(Random rand, ulong bound)
    {
        // Accepted values form a whole number of groups of size bound.
        ulong threshold = ulong.MaxValue - (ulong.MaxValue % bound);

        while (true)
        {
            ulong value = NextUInt64(rand);
            if (value < threshold)
            {
                return value % bound;
            }
        }
    }

    /// <summary>
    /// Returns a random 64-bit unsigned integer built from eight random bytes.
    /// </summary>
    /// <param name="rand">The random number generator.</param>
    /// <returns>A random value across the full <see cref="ulong"/> range.</returns>
    private static ulong NextUInt64(Random rand)
    {
        Span<byte> buffer = stackalloc byte[sizeof(ulong)];
        rand.NextBytes(buffer);
        return BitConverter.ToUInt64(buffer);
    }
    #endregion
}
