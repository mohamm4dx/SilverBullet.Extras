using System.Collections.Concurrent;
using System.Globalization;
using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Utility class used for mapping from a characterSet to an <see cref="Encoding"/>.<br/>
/// <br/>
/// The functionality of the class can be altered by adding mappings
/// using <see cref="AddMapping"/> and by adding a <see cref="FallbackDecoder"/>.<br/>
/// </summary>
public static class EncodingResolver
{
    #region Constructor
    /// <summary>
    /// Initializes the <see cref="EncodingResolver"/> with its default mappings.
    /// </summary>
    static EncodingResolver()
    {
        Reset();
    }
    #endregion

    #region Fields
    private static readonly ConcurrentDictionary<string, Encoding> _encodingMap =
        new ConcurrentDictionary<string, Encoding>(StringComparer.OrdinalIgnoreCase);

    // volatile makes writes to the reference visible to other threads without caching.
    private static volatile FallbackDecoderDelegate? _fallbackDecoder;
    #endregion

    #region Properties
    /// <summary>
    /// Sets the decoder that is called when neither the mappings nor the general lookup find an encoding.
    /// </summary>
    public static FallbackDecoderDelegate? FallbackDecoder
    {
        private get => _fallbackDecoder;
        set => _fallbackDecoder = value;
    }
    #endregion

    #region Methods
    /// <summary>
    /// Parses a character set into an encoding.
    /// </summary>
    /// <param name="characterSet">The character set to parse.</param>
    /// <returns>An encoding which corresponds to the character set.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="characterSet"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">If the character set is not recognized and no <see cref="FallbackDecoder"/> resolves it.</exception>
    /// <exception cref="NotSupportedException">If the code page is not supported and no <see cref="FallbackDecoder"/> resolves it.</exception>
    public static Encoding FindEncoding(string characterSet)
    {
        ThrowHelper.ThrowIfNull(characterSet, nameof(characterSet));

        // Trim so that values pasted from attributes or config files still match.
        var name = characterSet.Trim();

        if (_encodingMap.TryGetValue(name, out var mappedEncoding))
        {
            return mappedEncoding;
        }

        try
        {
            return ResolveGeneral(name);
        }
        // Catch NotSupportedException as well (thrown by GetEncoding for unsupported codepages).
        catch (Exception ex) when (ex is ArgumentException || ex is NotSupportedException)
        {
            // The encoding could not be found generally.
            // Try to use the FallbackDecoder if it is defined.
            var fallback = FallbackDecoder;

            if (fallback == null)
            {
                throw; // Not defined: rethrow the caught exception, preserving the stack trace.
            }

            Encoding? fallbackDecoderResult = fallback(name);

            if (fallbackDecoderResult != null)
            {
                return fallbackDecoderResult;
            }

            // No solution was found: rethrow.
            throw;
        }
    }

    /// <summary>
    /// Non-throwing variant of <see cref="FindEncoding"/>.
    /// </summary>
    /// <param name="characterSet">The character set to parse; null or whitespace returns false.</param>
    /// <param name="encoding">The resolved encoding, or UTF-8 when resolution fails.</param>
    /// <returns>True if the character set resolved to an encoding.</returns>
    public static bool TryFindEncoding(string? characterSet, out Encoding encoding)
    {
        encoding = Encoding.UTF8;

        if (string.IsNullOrWhiteSpace(characterSet))
        {
            return false;
        }

        try
        {
            encoding = FindEncoding(characterSet);
            return true;
        }
        catch (ArgumentException)
        {
            return false;
        }
        catch (NotSupportedException)
        {
            return false;
        }
    }

    /// <summary>
    /// Puts a mapping from <paramref name="characterSet"/> to <paramref name="encoding"/>
    /// into the internal mapping dictionary.
    /// </summary>
    /// <param name="characterSet">The character set name to map. Matching is case-insensitive.</param>
    /// <param name="encoding">The encoding to return for <paramref name="characterSet"/>.</param>
    /// <exception cref="ArgumentNullException">If <paramref name="characterSet"/> or <paramref name="encoding"/> is <see langword="null"/>.</exception>
    public static void AddMapping(string characterSet, Encoding encoding)
    {
        ThrowHelper.ThrowIfNull(characterSet, nameof(characterSet));
        ThrowHelper.ThrowIfNull(encoding, nameof(encoding));

        _encodingMap[characterSet.Trim()] = encoding;
    }

    /// <summary>
    /// Used to reset this static class to facilitate isolated unit testing.
    /// </summary>
    internal static void Reset()
    {
        _encodingMap.Clear();
        FallbackDecoder = null;

        // Some emails incorrectly specify the encoding as utf8, but it should have been utf-8.
        AddMapping("utf8", Encoding.UTF8);
        AddMapping("binary", Encoding.ASCII);
    }

    /// <summary>
    /// Handles codepage names (e.g. "CP1256", "windows-1256") and missing hyphens after ISO (e.g. "ISO8859-15"),
    /// then falls back to <see cref="Encoding.GetEncoding(string)"/>.
    /// </summary>
    private static Encoding ResolveGeneral(string name)
    {
        if (int.TryParse(name, NumberStyles.None, CultureInfo.InvariantCulture, out int numericCodePage) && numericCodePage > 0)
            return Encoding.GetEncoding(numericCodePage);

        var upper = name.ToUpperInvariant();

        if (upper.Contains("WINDOWS") || upper.Contains("CP"))
        {
            // The name seems to contain a codepage value.
            var codepageStr = upper.Replace("CP", string.Empty).Replace("WINDOWS", string.Empty).Replace("-", string.Empty);

            // TryParse prevents FormatException when the string contains non-numeric characters.
            if (int.TryParse(codepageStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int codepageNumber))
            {
                return Encoding.GetEncoding(codepageNumber);
            }
        }

        // Handle missing hyphen after ISO, e.g. ISO8859-15 (#36).
        if (upper.Length > 3 && upper.StartsWith("ISO", StringComparison.Ordinal) && char.IsDigit(upper[3]))
        {
            return Encoding.GetEncoding("iso-" + name.Substring(3));
        }

        return Encoding.GetEncoding(name);
    }
    #endregion

    #region Delegates
    /// <summary>
    /// Resolves a character set that has no mapping and cannot be found by the general lookup.
    /// </summary>
    /// <param name="characterSet">The character set that could not be resolved.</param>
    /// <returns>The encoding for the character set, or <see langword="null"/> if it cannot be resolved.</returns>
    public delegate Encoding? FallbackDecoderDelegate(string characterSet);
    #endregion
}
