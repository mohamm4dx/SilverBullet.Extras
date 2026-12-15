using System.Collections.Concurrent;

namespace SilverBullet.Extras;

/// <summary>
/// A static facade that maps culture codes to word-to-number converter strategies and runs the matching one.
/// Unregistered cultures fall back to the English converter.
/// </summary>
public static class WordsToNumberConverter
{
    #region Constructor
    static WordsToNumberConverter()
    {
        var english = new EnglishWordsToNumberConverter();
        var persian = new PersianWordsToNumberConverter();

        Register("en", english);
        Register("en-US", english);
        Register("en-GB", english);

        Register("fa", persian);
        Register("fa-IR", persian);
    }
    #endregion

    #region Constants
    // The culture used when the requested culture has no registered converter.
    private const string DefaultCultureCode = "en";
    #endregion

    #region Fields
    private static readonly ConcurrentDictionary<string, IWordsToNumberConverter> _converters = new(StringComparer.OrdinalIgnoreCase);
    #endregion

    #region Methods
    /// <summary>
    /// Registers a converter strategy for a culture code. Registering an existing code replaces its converter.
    /// </summary>
    /// <param name="cultureCode">The culture code (for example, "en" or "fa") to associate with the converter.</param>
    /// <param name="converter">The <see cref="IWordsToNumberConverter"/> that handles conversion for this culture.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="cultureCode"/> is null, empty, or whitespace.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="converter"/> is null.</exception>
    public static void Register(string cultureCode, IWordsToNumberConverter converter)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(cultureCode, paramName: nameof(cultureCode));
        ThrowHelper.ThrowIfNull(converter, nameof(converter));

        _converters[cultureCode] = converter;
    }

    /// <summary>
    /// Converts a string of number words into a long integer using the converter for the specified culture.
    /// If no converter is registered for that culture, the English converter is used.
    /// </summary>
    /// <param name="words">The string containing the number words.</param>
    /// <param name="cultureCode">The culture code that selects the converter. The default is "en".</param>
    /// <returns>The calculated numeric value.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="words"/> or <paramref name="cultureCode"/> is null.</exception>
    /// <exception cref="NotSupportedException">Thrown when no converter exists for the culture and the English fallback is not registered.</exception>
    public static long ToNumber(this string words, string cultureCode = "en")
    {
        ThrowHelper.ThrowIfNull(words, nameof(words));
        ThrowHelper.ThrowIfNull(cultureCode, nameof(cultureCode));

        IWordsToNumberConverter converter = ResolveConverter(cultureCode);
        return converter.Convert(words);
    }

    /// <summary>
    /// Finds the converter for a culture code, or the default converter if the culture is not registered.
    /// </summary>
    /// <param name="cultureCode">The requested culture code.</param>
    /// <returns>The matching converter.</returns>
    /// <exception cref="NotSupportedException">Thrown when neither the requested culture nor the default culture is registered.</exception>
    private static IWordsToNumberConverter ResolveConverter(string cultureCode)
    {
        if (_converters.TryGetValue(cultureCode, out var converter))
        {
            return converter;
        }

        if (!_converters.TryGetValue(DefaultCultureCode, out converter))
        {
            ThrowHelper.Throw<NotSupportedException>(
                $"No converter registered for culture '{cultureCode}' and fallback to '{DefaultCultureCode}' failed.");
        }

        // Throw never returns, so converter is non-null here; the compiler cannot see this.
        return converter!;
    }
    #endregion
}
