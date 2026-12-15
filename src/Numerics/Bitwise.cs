using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Provides utility methods for converting between byte arrays and their binary string (bit sequence) representations,
/// as well as bitwise packing and unpacking of integers.
/// </summary>
public static class Bitwise
{
    #region Methods
    /// <summary>
    /// Converts a binary string (consisting of '0's and '1's) to a byte array.
    /// Spaces within the string are automatically ignored.
    /// </summary>
    /// <param name="str">The binary string to convert. Can optionally contain spaces for readability.</param>
    /// <param name="addPadding">If set to <c>true</c>, pads the string to the left with '0's to ensure its length is a multiple of 8 bits before conversion.</param>
    /// <returns>A byte array representing the binary sequence.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="str"/> is null.</exception>
    /// <exception cref="FormatException">Thrown if the string contains characters other than '0', '1', or space.</exception>
    public static byte[] ToByteArray(string str, bool addPadding = true)
    {
        ThrowHelper.ThrowIfNull(str, nameof(str));

        str = str.Replace(" ", string.Empty);

        if (addPadding)
        {
            str = str.PadLeftToNearestMultiple(8, '0');
        }

        return [.. (from octet in str.SplitInChunks(8, false)
                    select Convert.ToByte(octet, 2))];
    }

    /// <summary>
    /// Converts a byte array into a continuous binary string representation (e.g., "1010101000001111").
    /// Each byte is guaranteed to be represented by exactly 8 bits, padded with leading zeros if necessary.
    /// </summary>
    /// <param name="bytes">The byte array to convert.</param>
    /// <returns>A string consisting of '0's and '1's representing the binary value of the byte array.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="bytes"/> is null.</exception>
    public static string ToBinaryString(byte[] bytes)
    {
        ThrowHelper.ThrowIfNull(bytes, nameof(bytes));

        var sb = new StringBuilder(bytes.Length * 8);
        foreach (var b in bytes)
        {
            sb.Append(Convert.ToString(b, 2).PadLeft(8, '0'));
        }
        return sb.ToString();
    }

    /// <summary>
    /// Combines two 32-bit integers into a single 64-bit long.
    /// </summary>
    /// <param name="highPart">The integer value intended for the most significant 32 bits (high part).</param>
    /// <param name="lowPart">The integer value intended for the least significant 32 bits (low part).</param>
    /// <returns>A 64-bit long value composed of the two input 32-bit integers.</returns>
    public static long PackIntsToLong(int highPart, int lowPart)
    {
        long l = (long)highPart << 32;
        l |= (uint)lowPart;
        return l;
    }

    /// <summary>
    /// Splits a packed 64-bit long into its two constituent 32-bit integers.
    /// </summary>
    /// <param name="packedId">The 64-bit long value containing the packed integers.</param>
    /// <returns>A tuple containing <c>lowPart</c> (lower 32 bits) and <c>highPart</c> (upper 32 bits).</returns>
    /// <remarks>
    /// Masking with <c>uint.MaxValue</c> extracts the lower 32 bits, which is then cast back to <c>int</c>.
    /// Right shifting the long by 32 bits yields the upper 32 bits.
    /// </remarks>
    public static (int lowPart, int highPart) SplitLongToInts(long packedId)
    {
        return ((int)(packedId & uint.MaxValue), (int)(packedId >> 32));
    }
    #endregion
}
