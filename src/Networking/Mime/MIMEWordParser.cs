using System.Text.RegularExpressions;

namespace SilverBullet.Extras;

/// <summary>
/// Utility class for parsing and decoding MIME encoded word strings.
/// Encoded words are only in ASCII but can embed information about characters in other character sets.
/// The format is specified in a way best summarized by a BNF:
/// <c>"=?" character_set "?" encoding "?" encoded-text "?="</c>
/// </summary>
public static class MIMEWordParser
{
    #region Fields
    /// <summary>
    /// Matches the exact whitespace between two encoded words: "?=" and "=?"
    /// </summary>
    private static readonly Regex AdjacentWordsWhitespaceRegex = new Regex(
        @"(\?\=)\s+(\=\?)",
        RegexOptions.Compiled);

    /// <summary>
    /// Matches MIME encoded words in the format =?charset?encoding?content?=
    /// where encoding is restricted to B (Base64) or Q (Quoted-Printable).
    /// </summary>
    private static readonly Regex EncodedWordRegex = new Regex(
        @"\=\?(?<Charset>[^\?]+)\?(?<Encoding>[bBqQ])\?(?<Content>.*?)\?\=",
        RegexOptions.Compiled);
    #endregion

    #region Methods
    /// <summary>
    /// Decodes text that is encoded with the MIME encoded word format.
    /// This method will decode any encoded-word found in the input string,
    /// leaving non-encoded parts untouched.
    /// </summary>
    /// <param name="encodedWords">Source text that may contain encoded words.</param>
    /// <returns>Decoded text with all encoded words replaced by their decoded equivalents.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="encodedWords"/> is null.</exception>
    public static string Decode(string encodedWords)
    {
        ThrowHelper.ThrowIfNull(encodedWords, nameof(encodedWords));

        // Remove linear-white-space between adjacent encoded-words (as per RFC 2047).
        var cleanedWords = AdjacentWordsWhitespaceRegex.Replace(encodedWords, "$1$2");

        // Decode all encoded words in a single pass using MatchEvaluator.
        return EncodedWordRegex.Replace(cleanedWords, DecodeMatch);
    }

    /// <summary>
    /// Evaluator method used by Regex.Replace to decode each match efficiently.
    /// </summary>
    private static string DecodeMatch(Match match)
    {
        var encodedText = match.Groups["Content"].Value;
        var encoding = match.Groups["Encoding"].Value;
        var charset = match.Groups["Charset"].Value;

        var charsetEncoding = EncodingResolver.FindEncoding(charset);

        if (encoding.Equals("B", StringComparison.OrdinalIgnoreCase))
        {
            return Base64.Decode(encodedText, charsetEncoding);
        }
        else
        {
            // Q encoding (Quoted-Printable)
            return QuotedPrintable.DecodeEncodedWord(encodedText, charsetEncoding);
        }
    }
    #endregion
}
