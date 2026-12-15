using System.Collections.Concurrent;

namespace SilverBullet.Extras;

/// <summary>
/// Provides functionality to convert numbers into words across multiple languages.
/// Acts as a central registry for different language converters.
/// </summary>
public static class NumberToWordsConverter
{
    #region Constructor
    /// <summary>
    /// Initializes default converters.
    /// </summary>
    static NumberToWordsConverter()
    {
        // Register default languages
        var english = new EnglishNumberConverter();
        var persian = new PersianNumberConverter();

        Register("en", english);
        Register("en-US", english);
        Register("en-GB", english);

        Register("fa", persian);
        Register("fa-IR", persian);
    }
    #endregion

    #region Fields
    private static readonly ConcurrentDictionary<string, INumberToWordsConverter> _converters =
        new(StringComparer.OrdinalIgnoreCase);
    #endregion

    #region Methods
    /// <summary>
    /// Registers a new converter for a specific culture code dynamically.
    /// </summary>
    /// <param name="cultureCode">The culture code (e.g., "de-DE").</param>
    /// <param name="converter">The implementation of the converter.</param>
    public static void Register(string cultureCode, INumberToWordsConverter converter)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(cultureCode, paramName: nameof(cultureCode));
        ThrowHelper.ThrowIfNull(converter, nameof(converter));

        _converters[cultureCode] = converter;
    }

    /// <summary>
    /// Converts a <see cref="long"/> to its word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="cultureCode">The culture code (e.g., "en", "fa"). Defaults to "en".</param>
    /// <returns>The number converted to words.</returns>
    public static string ToWords(this long number, string cultureCode = "en")
    {
        if (_converters.TryGetValue(cultureCode, out var converter))
        {
            return converter.Convert(number);
        }

        // Fallback: Safely attempt to get the default "en" converter lock-free
        if (_converters.TryGetValue("en", out var defaultConverter))
        {
            return defaultConverter.Convert(number);
        }

        throw new NotSupportedException($"No converter registered for culture '{cultureCode}' and default 'en' is missing.");
    }

    /// <summary>
    /// Converts an <see cref="int"/> to its word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <param name="cultureCode">The culture code (e.g., "en", "fa"). Defaults to "en".</param>
    public static string ToWords(this int number, string cultureCode = "en")
    {
        return ToWords((long)number, cultureCode);
    }
    #endregion
}
