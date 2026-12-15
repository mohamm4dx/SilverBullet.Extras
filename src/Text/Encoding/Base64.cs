using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Utility class for dealing with Base64 encoded strings.
/// Optimized for performance and minimal memory allocations.
/// </summary>
public static class Base64
{
    #region Constants
    private const int BlockSize = 4;
    #endregion

    #region Methods
    /// <summary>
    /// Decodes a Base64 encoded string into a byte array.
    /// </summary>
    /// <param name="base64Encoded">The Base64 string to decode.</param>
    /// <param name="urlEncoded">Set to <c>true</c> if the input is URL-safe Base64 (uses '-' and '_' in place of '+' and '/'). Padding is optional.</param>
    /// <returns>A byte array decoded from the Base64 string.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="base64Encoded"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="base64Encoded"/> is empty or whitespace.</exception>
    /// <exception cref="FormatException">Thrown if the provided string is not a valid Base64 string.</exception>
    public static byte[] Decode(string base64Encoded, bool urlEncoded = false)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(base64Encoded, paramName: nameof(base64Encoded));

        if (urlEncoded)
        {
            base64Encoded = UrlDecode(base64Encoded);
        }

        try
        {
            return Convert.FromBase64String(base64Encoded);
        }
        catch (FormatException e)
        {
            throw new FormatException("The provided string is not a valid Base64 string.", e);
        }
    }

    /// <summary>
    /// Decodes a Base64 encoded string into a plain string using a specified <see cref="Encoding"/>.
    /// </summary>
    /// <param name="base64Encoded">Source string to decode.</param>
    /// <param name="encoding">The encoding to use for interpreting the decoded byte array.</param>
    /// <param name="urlEncoded">Set to <c>true</c> if the input is URL-safe Base64. Padding is optional.</param>
    /// <returns>The decoded plain string.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="base64Encoded"/> or <paramref name="encoding"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown if <paramref name="base64Encoded"/> is empty or whitespace.</exception>
    /// <exception cref="FormatException">Thrown if the provided string is not a valid Base64 string.</exception>
    public static string Decode(string base64Encoded, Encoding encoding, bool urlEncoded = false)
    {
        ThrowHelper.ThrowIfNull(base64Encoded, nameof(base64Encoded));
        ThrowHelper.ThrowIfNull(encoding, nameof(encoding));

        var decodedBytes = Decode(base64Encoded, urlEncoded);
        return encoding.GetString(decodedBytes);
    }

    /// <summary>
    /// Encodes a byte array into a Base64 string.
    /// </summary>
    /// <param name="data">The byte array to encode. This parameter cannot be null.</param>
    /// <param name="urlEncoded">Set to <c>true</c> to return a URL-safe Base64 string (replaces '+' with '-', '/' with '_', and removes padding).</param>
    /// <param name="options">Options for formatting the Base64 string.</param>
    /// <returns>A Base64 encoded string representing the input byte array.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="data"/> is null.</exception>
    public static string Encode(byte[] data, bool urlEncoded = false, Base64FormattingOptions options = Base64FormattingOptions.None)
    {
        ThrowHelper.ThrowIfNull(data, nameof(data));

        var base64 = Convert.ToBase64String(data, options);
        return urlEncoded ? UrlEncode(base64) : base64;
    }

    /// <summary>
    /// Validates whether the provided string is a standard Base64 string.
    /// Leading and trailing whitespace is ignored. Embedded whitespace is rejected.
    /// </summary>
    /// <param name="base64Encoded">The string to validate.</param>
    /// <returns><c>true</c> if valid, otherwise <c>false</c>.</returns>
    public static bool IsValidBase64(this string base64Encoded)
    {
        if (string.IsNullOrWhiteSpace(base64Encoded))
            return false;

        // Span trimming and the character loop below do not allocate.
        ReadOnlySpan<char> span = base64Encoded.AsSpan().Trim();

        if (span.Length % BlockSize != 0)
            return false;

        // Padding is allowed only as one or two trailing '=' characters.
        int paddingCount = 0;
        if (span[^1] == '=')
        {
            paddingCount = span[^2] == '=' ? 2 : 1;
        }

        int dataLength = span.Length - paddingCount;
        for (int i = 0; i < dataLength; i++)
        {
            if (!IsBase64Char(span[i]))
                return false;
        }

        return true;
    }

    // --- Helpers ---
    /// <summary>
    /// Determines whether a character belongs to the standard Base64 alphabet, excluding padding.
    /// </summary>
    /// <param name="c">The character to check.</param>
    /// <returns><c>true</c> if the character is in the alphabet; otherwise <c>false</c>.</returns>
    private static bool IsBase64Char(char c)
    {
        return (c >= 'a' && c <= 'z') ||
               (c >= 'A' && c <= 'Z') ||
               (c >= '0' && c <= '9') ||
               c == '+' || c == '/';
    }

    /// <summary>
    /// Converts a standard Base64 string to a URL-safe Base64 string.
    /// </summary>
    /// <param name="base64Str">The standard Base64 string.</param>
    /// <returns>The URL-safe string without padding.</returns>
    private static string UrlEncode(string base64Str)
    {
        if (string.IsNullOrEmpty(base64Str)) return base64Str;

        // Using TrimEnd('=') is vastly faster and allocates less memory than Split('=')[0]
        return base64Str.TrimEnd('=')
                        .Replace('+', '-')
                        .Replace('/', '_');
    }

    /// <summary>
    /// Restores a URL-safe Base64 string to a standard Base64 string with proper padding.
    /// </summary>
    /// <param name="base64Str">The URL-safe Base64 string, with or without padding.</param>
    /// <returns>The standard Base64 string with padding.</returns>
    /// <exception cref="FormatException">Thrown if the unpadded length is 1 modulo 4, which no valid Base64 string has.</exception>
    private static string UrlDecode(string base64Str)
    {
        if (string.IsNullOrEmpty(base64Str)) return base64Str;

        // Existing padding is removed first so it is recalculated from the data length alone.
        string unpadded = base64Str.TrimEnd('=');
        int remainder = unpadded.Length % BlockSize;

        ThrowHelper.ThrowIfInvalidFormat(remainder == 1, "Illegal base64url string length.");

        // A remainder of 2 needs "==" and a remainder of 3 needs "=".
        int padding = remainder == 0 ? 0 : BlockSize - remainder;

        var sb = new StringBuilder(unpadded.Length + padding);
        sb.Append(unpadded);
        sb.Replace('-', '+');
        sb.Replace('_', '/');

        if (padding > 0)
        {
            sb.Append('=', padding);
        }

        return sb.ToString();
    }
    #endregion
}
