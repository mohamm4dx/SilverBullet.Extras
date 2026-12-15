namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for arrays.
/// </summary>
public static class ArrayExtensions
{
    #region Methods
    // --- Public API ---
    /// <summary>
    /// Combines multiple arrays into a single array.
    /// </summary>
    /// <param name="arrays">Arrays to combine. Neither the collection nor its elements may be null.</param>
    /// <returns>A new array that contains the elements of all input arrays in order.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="arrays"/> or one of its elements is null.</exception>
    /// <remarks>
    /// This method uses <see cref="Buffer.BlockCopy(Array, int, Array, int, int)"/> to copy the contents of each array.
    /// </remarks>
    public static byte[] Combine(params byte[][] arrays)
    {
        ThrowHelper.ThrowIfNull(arrays, nameof(arrays));

        int total = 0;
        foreach (byte[] array in arrays)
        {
            ThrowHelper.ThrowIfNull(array, nameof(arrays));
            total = checked(total + array.Length);
        }

        byte[] rv = new byte[total];
        int offset = 0;
        foreach (byte[] array in arrays)
        {
            Buffer.BlockCopy(array, 0, rv, offset, array.Length);
            offset += array.Length;
        }
        return rv;
    }

    /// <summary>
    /// Combines two arrays into a single array.
    /// </summary>
    /// <param name="firstArray">First array to combine.</param>
    /// <param name="secondArray">Second array to combine.</param>
    /// <returns>A new array that contains the bytes of <paramref name="firstArray"/> followed by <paramref name="secondArray"/>.</returns>
    /// <exception cref="ArgumentNullException">An input array is null.</exception>
    public static byte[] Combine(this byte[] firstArray, byte[] secondArray)
    {
        ThrowHelper.ThrowIfNull(firstArray, nameof(firstArray));
        ThrowHelper.ThrowIfNull(secondArray, nameof(secondArray));
        var result = new byte[checked(firstArray.Length + secondArray.Length)];
        firstArray.AsSpan().CopyTo(result);
        secondArray.AsSpan().CopyTo(result.AsSpan(firstArray.Length));
        return result;
    }

    /// <summary>
    /// Converts a byte array to a readable string representation.
    /// </summary>
    /// <param name="bytes">Byte array to convert.</param>
    /// <param name="begin">Text written before the bytes.</param>
    /// <param name="end">Text written after the bytes.</param>
    /// <returns>A string such as "{1, 2, 3}" built from the bytes and the delimiters.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="bytes"/> is null.</exception>
    public static string ToReadableByteArray(this byte[] bytes, string begin = "{", string end = "}")
    {
        ThrowHelper.ThrowIfNull(bytes, nameof(bytes));
        return begin + string.Join(", ", bytes) + end;
    }

    /// <summary>
    /// Returns a new array with the item appended, and reports whether the item was added.
    /// </summary>
    /// <typeparam name="T">Type of array elements.</typeparam>
    /// <param name="array">The original array. It is updated to the result array.</param>
    /// <param name="item">The item to be added.</param>
    /// <param name="distinct">When true, the item is added only if it is not already present.</param>
    /// <returns>True if the item was added; false if <paramref name="distinct"/> prevented the addition.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="array"/> is null.</exception>
    public static bool Add<T>(ref T[] array, T item, bool distinct = true)
    {
        bool added = TryAppend(array, item, distinct, out T[] result);
        array = result;
        return added;
    }

    /// <summary>
    /// Returns a new array with the item appended, and reports whether the item was added.
    /// </summary>
    /// <typeparam name="T">Type of array elements.</typeparam>
    /// <param name="array">The original array. It is not modified.</param>
    /// <param name="item">The item to be added.</param>
    /// <param name="outArray">The result array. It is the same instance as <paramref name="array"/> when the item is not added.</param>
    /// <param name="distinct">When true, the item is added only if it is not already present.</param>
    /// <returns>True if the item was added; false if <paramref name="distinct"/> prevented the addition.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="array"/> is null.</exception>
    public static bool Add<T>(this T[] array, T item, out T[] outArray, bool distinct = true)
    {
        return TryAppend(array, item, distinct, out outArray);
    }

    /// <summary>
    /// Returns a new array with the item appended.
    /// </summary>
    /// <typeparam name="T">Type of array elements.</typeparam>
    /// <param name="array">The original array. It is not modified.</param>
    /// <param name="item">The item to be added.</param>
    /// <param name="distinct">When true, the item is added only if it is not already present; otherwise the original array is returned.</param>
    /// <returns>The array with the item added, or the original array instance if <paramref name="distinct"/> prevented the addition.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="array"/> is null.</exception>
    public static T[] Add<T>(this T[] array, T item, bool distinct = true)
    {
        TryAppend(array, item, distinct, out T[] result);
        return result;
    }

    /// <summary>
    /// Removes the first occurrence of an item and reports whether it was removed.
    /// </summary>
    /// <typeparam name="T">Type of array elements.</typeparam>
    /// <param name="array">The original array. It is updated to the result array.</param>
    /// <param name="item">Item to remove.</param>
    /// <param name="distinct">Not used.</param>
    /// <returns>True if the item was found and removed; otherwise false.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="array"/> is null.</exception>
    public static bool Remove<T>(ref T[] array, T item, bool distinct = true)
    {
        bool removed = TryRemoveFirst(array, item, out T[] result);
        array = result;
        return removed;
    }

    /// <summary>
    /// Removes the first occurrence of an item and reports whether it was removed.
    /// </summary>
    /// <typeparam name="T">Type of array elements.</typeparam>
    /// <param name="array">Original array. It is not modified.</param>
    /// <param name="item">Item to remove.</param>
    /// <param name="outArray">The result array. It is the same instance as <paramref name="array"/> when the item is not found.</param>
    /// <param name="distinct">Not used.</param>
    /// <returns>True if the item was found and removed; otherwise false.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="array"/> is null.</exception>
    public static bool Remove<T>(this T[] array, T item, out T[] outArray, bool distinct = true)
    {
        return TryRemoveFirst(array, item, out outArray);
    }

    /// <summary>
    /// Removes the first occurrence of an item and returns the resulting array.
    /// </summary>
    /// <typeparam name="T">Type of array elements.</typeparam>
    /// <param name="array">Original array. It is not modified.</param>
    /// <param name="item">Item to remove.</param>
    /// <param name="distinct">Not used.</param>
    /// <returns>The array without the item, or the original array instance if the item is not found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="array"/> is null.</exception>
    public static T[] Remove<T>(this T[] array, T item, bool distinct = true)
    {
        TryRemoveFirst(array, item, out T[] result);
        return result;
    }

    /// <summary>
    /// Converts a hexadecimal string to a byte array.
    /// </summary>
    /// <param name="hex">Hexadecimal string with an even number of characters.</param>
    /// <returns>Byte array with one element per pair of hexadecimal characters.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="hex"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="hex"/> has an odd length.</exception>
    /// <exception cref="FormatException"><paramref name="hex"/> contains a non-hexadecimal pair.</exception>
    public static byte[] ToByteArray(this string hex)
    {
        ThrowHelper.ThrowIfNull(hex, nameof(hex));
        ThrowHelper.ThrowIfInvalidArgument(hex.Length % 2 != 0, "Hexadecimal string length must be even.", nameof(hex));

#if NET11_0_OR_GREATER
        return Convert.FromHexString(hex);
#else
        var bytes = new byte[hex.Length / 2];
        for (int i = 0; i < bytes.Length; i++)
            bytes[i] = byte.Parse(hex.AsSpan(i * 2, 2), System.Globalization.NumberStyles.AllowHexSpecifier,
                System.Globalization.CultureInfo.InvariantCulture);
        return bytes;
#endif
    }

    /// <summary>
    /// Compares two arrays for equality, element by element.
    /// </summary>
    /// <typeparam name="T">Type of array elements.</typeparam>
    /// <param name="firstArray">First array.</param>
    /// <param name="secondArray">Second array.</param>
    /// <returns>True if the arrays have the same length and equal elements in the same order; otherwise false.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="firstArray"/> or <paramref name="secondArray"/> is null.</exception>
    public static bool AreEqual<T>(T[] firstArray, T[] secondArray)
    {
        ThrowHelper.ThrowIfNull(firstArray, nameof(firstArray));
        ThrowHelper.ThrowIfNull(secondArray, nameof(secondArray));
        if (firstArray.Length != secondArray.Length)
        {
            return false;
        }

        for (int i = 0; i < firstArray.Length; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(firstArray[i], secondArray[i]))
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Calculates the length of a null-terminated byte array, searching up to a specified maximum length.
    /// </summary>
    /// <param name="buffer">The byte array to analyze.</param>
    /// <param name="maxLength">The maximum number of bytes to examine. Values larger than the buffer length are capped to it.</param>
    /// <returns>The index of the first zero byte, or the number of examined bytes if no zero byte is found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxLength"/> is negative.</exception>
    public static int NullTerminatedLength(this byte[] buffer, int maxLength)
    {
        ThrowHelper.ThrowIfNull(buffer, nameof(buffer));
        ThrowHelper.ThrowIfOutOfRange(maxLength < 0, "Maximum length must not be negative.", nameof(maxLength));

        int limit = Math.Min(maxLength, buffer.Length);
        int length = 0;
        while (length < limit && buffer[length] != 0)
        {
            length++;
        }
        return length;
    }

    /// <summary>
    /// Creates a new byte array that is a truncated copy of the specified byte array.
    /// </summary>
    /// <param name="buffer">The byte array to truncate and copy.</param>
    /// <param name="maxLength">The maximum length of the new byte array.</param>
    /// <returns>A new byte array containing at most <paramref name="maxLength"/> bytes from the original array.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="buffer"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxLength"/> is negative.</exception>
    public static byte[] TruncateAndCopy(this byte[] buffer, int maxLength)
    {
        ThrowHelper.ThrowIfNull(buffer, nameof(buffer));
        ThrowHelper.ThrowIfOutOfRange(maxLength < 0, "Maximum length must not be negative.", nameof(maxLength));

        var truncatedBuffer = new byte[Math.Min(buffer.Length, maxLength)];
        Array.Copy(buffer, truncatedBuffer, truncatedBuffer.Length);
        return truncatedBuffer;
    }

    /// <summary>
    /// Converts a byte array to an uppercase hexadecimal string.
    /// </summary>
    /// <param name="bytes">The byte array to convert.</param>
    /// <returns>An uppercase hexadecimal string with two characters per byte.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="bytes"/> is null.</exception>
    public static string ToHex(this byte[] bytes)
    {
        ThrowHelper.ThrowIfNull(bytes, nameof(bytes));

#if NET11_0_OR_GREATER
        return Convert.ToHexString(bytes);
#else
        return string.Create(checked(bytes.Length * 2), bytes, static (chars, source) =>
        {
            for (int i = 0; i < source.Length; i++)
            {
                chars[i * 2] = ToHexDigit(source[i] >> 4);
                chars[i * 2 + 1] = ToHexDigit(source[i] & 0xF);
            }
        });
#endif
    }

    /// <summary>
    /// Converts a byte array to a Base64-encoded string.
    /// </summary>
    /// <param name="bytes">The byte array to convert.</param>
    /// <returns>The Base64-encoded string.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="bytes"/> is null.</exception>
    public static string ToBase64(this byte[] bytes)
    {
        ThrowHelper.ThrowIfNull(bytes, nameof(bytes));
        return Base64.Encode(bytes);
    }

    /// <summary>
    /// Converts a port number to a 2-byte array in big-endian order.
    /// </summary>
    /// <param name="port">The port number, from 0 to 65535.</param>
    /// <returns>A 2-element array: the high byte, then the low byte.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="port"/> is outside 0 to 65535.</exception>
    public static byte[] GetPortBytes(this int port)
    {
        ThrowHelper.ThrowIfOutOfRange(port < 0 || port > 65535, "Port must be between 0 and 65535.", nameof(port));
        return [(byte)(port >> 8), (byte)(port & 0xFF)];
    }

    /// <summary>
    /// Merges two byte arrays into one.
    /// </summary>
    /// <param name="first">The first byte array, or null.</param>
    /// <param name="second">The second byte array, or null.</param>
    /// <returns>
    /// A new array containing the bytes of <paramref name="first"/> followed by <paramref name="second"/>.
    /// If one input is null, the other input instance is returned. If both are null, null is returned.
    /// </returns>
    public static byte[]? Merge(this byte[]? first, byte[]? second)
    {
        if (first is null) return second;
        if (second is null) return first;

        var merged = new byte[first.Length + second.Length];
        Buffer.BlockCopy(first, 0, merged, 0, first.Length);
        Buffer.BlockCopy(second, 0, merged, first.Length, second.Length);
        return merged;
    }

    // --- Helpers ---
    /// <summary>
    /// Appends an item to an array, or returns the original array when the item is already present and <paramref name="distinct"/> is true.
    /// </summary>
    private static bool TryAppend<T>(T[] array, T item, bool distinct, out T[] result)
    {
        ThrowHelper.ThrowIfNull(array, nameof(array));

        if (distinct && Array.IndexOf(array, item) >= 0)
        {
            result = array;
            return false;
        }

        result = new T[array.Length + 1];
        Array.Copy(array, result, array.Length);
        result[array.Length] = item;
        return true;
    }

    /// <summary>
    /// Removes the first occurrence of an item, or returns the original array when the item is not found.
    /// </summary>
    private static bool TryRemoveFirst<T>(T[] array, T item, out T[] result)
    {
        ThrowHelper.ThrowIfNull(array, nameof(array));

        int index = Array.IndexOf(array, item);
        if (index < 0)
        {
            result = array;
            return false;
        }

        result = new T[array.Length - 1];
        Array.Copy(array, 0, result, 0, index);
        Array.Copy(array, index + 1, result, index, array.Length - index - 1);
        return true;
    }

    /// <summary>
    /// Maps a nibble value from 0 to 15 to its uppercase hexadecimal character.
    /// </summary>
    private static char ToHexDigit(int nibble)
    {
        return (char)(nibble < 10 ? '0' + nibble : 'A' + nibble - 10);
    }
    #endregion
}
