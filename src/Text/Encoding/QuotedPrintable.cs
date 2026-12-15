using System.Text;
using System.Text.RegularExpressions;

namespace SilverBullet.Extras;

/// <summary>
/// Decodes Quoted-Printable text as defined in RFC 2045 and RFC 2047.
/// </summary>
public static class QuotedPrintable
{
    #region Fields
    /// <summary>
    /// Matches illegal control characters, excluding carriage return and line feed.
    /// </summary>
    private static readonly Regex IllegalControlCharsRegex = new Regex(
        @"[\x00-\x08\x0B\x0C\x0E-\x1F\x7F]",
        RegexOptions.Compiled);
    #endregion

    #region Methods
    // --- Public API ---

    /// <summary>
    /// Decodes a Quoted-Printable encoded word and returns the resulting string using the specified encoding.
    /// Typically used for decoding email headers (RFC 2047).
    /// </summary>
    /// <param name="toDecode">The Quoted-Printable encoded string to decode.</param>
    /// <param name="encoding">The character encoding to use for converting the decoded bytes into a string.</param>
    /// <returns>The decoded string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="toDecode"/> or <paramref name="encoding"/> is null.</exception>
    public static string DecodeEncodedWord(string toDecode, Encoding encoding)
    {
        ThrowHelper.ThrowIfNull(toDecode, nameof(toDecode));
        ThrowHelper.ThrowIfNull(encoding, nameof(encoding));

        // In the encoded word variant '_' represents a space.
        byte[] decodedBytes = Rfc2047QuotedPrintableDecode(toDecode, encodedWordVariant: true);
        return encoding.GetString(decodedBytes);
    }

    /// <summary>
    /// Decodes a Quoted-Printable encoded string into a raw byte array.
    /// Typically used for decoding email body content (Content-Transfer-Encoding).
    /// </summary>
    /// <param name="toDecode">The Quoted-Printable encoded string to decode.</param>
    /// <returns>A byte array containing the decoded data.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="toDecode"/> is null.</exception>
    public static byte[] DecodeContentTransferEncoding(string toDecode)
    {
        ThrowHelper.ThrowIfNull(toDecode, nameof(toDecode));

        // In the body variant '_' is a literal character.
        return Rfc2047QuotedPrintableDecode(toDecode, encodedWordVariant: false);
    }

    // --- Helpers ---

    /// <summary>
    /// Decodes the Quoted-Printable string without using exceptions for flow control.
    /// </summary>
    /// <param name="toDecode">The input string to decode.</param>
    /// <param name="encodedWordVariant">If true, replaces '_' with space (0x20) as per RFC 2047.</param>
    /// <returns>A byte array of the decoded content.</returns>
    private static byte[] Rfc2047QuotedPrintableDecode(string toDecode, bool encodedWordVariant)
    {
        // Sanitize input by removing illegal characters and isolated carriage returns/line feeds.
        toDecode = RemoveIllegalControlCharacters(toDecode);

        byte[] buffer = new byte[toDecode.Length];
        int bufferIndex = 0;

        for (int i = 0; i < toDecode.Length; i++)
        {
            char currentChar = toDecode[i];

            if (currentChar == '=')
            {
                // Fewer than 3 characters left: no room for a hex pair or soft break.
                if (toDecode.Length - i < 3)
                {
                    for (int j = i; j < toDecode.Length; j++)
                    {
                        buffer[bufferIndex++] = (byte)toDecode[j];
                    }

                    break;
                }

                char c1 = toDecode[i + 1];
                char c2 = toDecode[i + 2];

                // A soft line break is ignored.
                if (c1 == '\r' && c2 == '\n')
                {
                    i += 2;
                    continue;
                }

                if (IsHexDigit(c1) && IsHexDigit(c2))
                {
                    buffer[bufferIndex++] = (byte)((GetHexValue(c1) << 4) + GetHexValue(c2));
                    i += 2;
                }
                else
                {
                    // Invalid hex sequence: keep '=' as a literal character.
                    buffer[bufferIndex++] = (byte)'=';
                }
            }
            else if (currentChar == '_' && encodedWordVariant)
            {
                buffer[bufferIndex++] = 0x20;
            }
            else
            {
                buffer[bufferIndex++] = (byte)currentChar;
            }
        }

        // Return the buffer directly when it is exactly full to avoid a copy.
        if (bufferIndex == buffer.Length)
        {
            return buffer;
        }

        byte[] exactResult = new byte[bufferIndex];
        Buffer.BlockCopy(buffer, 0, exactResult, 0, bufferIndex);
        return exactResult;
    }

    /// <summary>
    /// Removes illegal control characters and orphaned carriage returns/line feeds from the input string.
    /// </summary>
    /// <param name="input">The raw string.</param>
    /// <returns>A sanitized string safe for decoding.</returns>
    private static string RemoveIllegalControlCharacters(string input)
    {
        input = RemoveUnpairedLineBreaks(input);
        return IllegalControlCharsRegex.Replace(input, string.Empty);
    }

    /// <summary>
    /// Removes isolated '\r' or '\n' characters that are not part of a proper "\r\n" pair.
    /// </summary>
    /// <param name="input">The string to process.</param>
    /// <returns>A string with only paired "\r\n" line breaks.</returns>
    private static string RemoveUnpairedLineBreaks(string input)
    {
        StringBuilder result = new StringBuilder(input.Length);

        for (int i = 0; i < input.Length; i++)
        {
            // Skip isolated carriage return.
            if (input[i] == '\r' && (i + 1 >= input.Length || input[i + 1] != '\n'))
            {
                continue;
            }

            // Skip isolated line feed.
            if (input[i] == '\n' && (i == 0 || input[i - 1] != '\r'))
            {
                continue;
            }

            result.Append(input[i]);
        }

        return result.ToString();
    }

    /// <summary>
    /// Determines whether a character is a valid hexadecimal digit.
    /// </summary>
    /// <param name="c">The character to check.</param>
    /// <returns>True if the character is a hex digit; otherwise, false.</returns>
    private static bool IsHexDigit(char c)
    {
        return (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f');
    }

    /// <summary>
    /// Converts a hexadecimal character to its integer value.
    /// Assumes the character has already been validated by <see cref="IsHexDigit"/>.
    /// </summary>
    /// <param name="c">The hex character to convert.</param>
    /// <returns>The integer equivalent (0-15).</returns>
    private static int GetHexValue(char c)
    {
        if (c >= '0' && c <= '9') return c - '0';
        if (c >= 'A' && c <= 'F') return c - 'A' + 10;
        if (c >= 'a' && c <= 'f') return c - 'a' + 10;

        return 0;
    }
    #endregion
}
