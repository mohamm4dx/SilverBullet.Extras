using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Extension methods for <see cref="StringBuilder"/>.
/// </summary>
public static class StringBuilderExtensions
{
    #region Methods
    // --- Public API ---
    /// <summary>
    /// Appends the URL-encoded form of a string to the <see cref="StringBuilder"/>, encoding it in chunks.
    /// Chunk boundaries never split a UTF-16 surrogate pair.
    /// </summary>
    /// <param name="sb">The <see cref="StringBuilder"/> to append to.</param>
    /// <param name="valueToEncode">The string to encode and append. If null or empty, nothing is appended.</param>
    /// <param name="chunkSize">The maximum number of characters encoded per call to <see cref="Uri.EscapeDataString(string)"/>. Must be greater than 0.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="sb"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="chunkSize"/> is less than 1.</exception>
    /// <remarks>Chunking bounds the size of each <see cref="Uri.EscapeDataString(string)"/> input, which older .NET Framework versions limited to about 32,766 characters.</remarks>
    public static void AppendUrlEncoded(this StringBuilder sb, string? valueToEncode, int chunkSize = 2080)
    {
        ThrowHelper.ThrowIfNull(sb, nameof(sb));
        ThrowHelper.ThrowIfOutOfRange(chunkSize < 1, "Chunk size must be greater than 0.", nameof(chunkSize));

        if (string.IsNullOrEmpty(valueToEncode))
        {
            return;
        }

        int index = 0;
        while (index < valueToEncode.Length)
        {
            int length = Math.Min(chunkSize, valueToEncode.Length - index);

            // Keep a surrogate pair together; a split pair would be encoded as U+FFFD.
            int last = index + length - 1;
            if (last < valueToEncode.Length - 1
                && char.IsHighSurrogate(valueToEncode[last])
                && char.IsLowSurrogate(valueToEncode[last + 1]))
            {
                length = length == 1 ? 2 : length - 1;
            }

            sb.Append(Uri.EscapeDataString(valueToEncode.Substring(index, length)));
            index += length;
        }
    }
    #endregion
}
