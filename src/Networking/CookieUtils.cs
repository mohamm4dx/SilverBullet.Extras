namespace SilverBullet.Extras;

/// <summary>
/// Provides functionality for normalizing and processing cookies according to the application's requirements.
/// </summary>
public static class CookieUtils
{
    #region Constants
    private const string expireKey = "expires=";
    private const string invalidYear = "9999";
    #endregion

    #region Properties
    /// <summary>
    /// Indicates whether the cookie filtering process is enabled.
    /// If set to true, the filtering logic will be applied; otherwise, the raw cookie will be returned as is.
    /// </summary>
    public static bool Enabled { get; set; } = true;

    /// <summary>
    /// Indicates whether leading and trailing whitespaces should be removed from the cookie string.
    /// </summary>
    public static bool Trim { get; set; } = true;

    /// <summary>
    /// Indicates whether the "path" attribute of the cookie should be filtered out.
    /// </summary>
    public static bool Path { get; set; } = true;

    /// <summary>
    /// Indicates whether values ending with a comma should be filtered out from the cookie string.
    /// </summary>
    public static bool CommaEndingValue { get; set; } = true;
    #endregion

    #region Methods
    /// <summary>
    /// Normalizes a cookie string according to the class settings for use in native storage.
    /// </summary>
    /// <param name="rawCookie">The raw cookie string with all parameters.</param>
    /// <returns>The normalized cookie as a string with all normalized parameters.</returns>
    public static string Normalize(string rawCookie)
    {
        return !Enabled ? rawCookie
            : rawCookie
                .RemoveExtraSpaces()
                .StandardizePath()
                .CorrectExpireYear()
                .ReplaceTrailingCommas();
    }

    /// <summary>
    /// Retrieves a valid domain from the given input, trimming and manipulating it as needed.
    /// </summary>
    /// <param name="input">The domain or URL to inspect.</param>
    /// <returns>A valid domain string or null if the input domain is invalid</returns>
    public static string? GetDomain(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return null;
        input = input.Trim('\t', '\n', '\r', ' ');
        var isWildCard = input.Length > 1 && input[0] == '.';
        var isFirstLevel = input.IndexOf('.', 1) == -1;
        // Local wildcard domains aren't accepted by CookieStorage and native CookieContainer.
        return isWildCard && isFirstLevel ? input.Substring(1) : input;
    }

    /// <summary>
    /// Removes extra spaces from a cookie string.
    /// </summary>
    /// <param name="rawCookie">The raw cookie string</param>
    /// <returns>The cookie string with extra spaces removed</returns>
    private static string RemoveExtraSpaces(this string rawCookie)
    {
        return !Trim ? rawCookie : rawCookie.Trim();
    }

    /// <summary>
    /// Replaces the path value in the cookie string with a standardized path "/".
    /// </summary>
    private static string StandardizePath(this string rawCookie)
    {
        if (!Path)
            return rawCookie;

        const string path = "path=/";
        int pathIndex = rawCookie.IndexOf(path, 0, StringComparison.OrdinalIgnoreCase);
        if (pathIndex == -1)
            return rawCookie;

        pathIndex += path.Length;
        if (pathIndex >= rawCookie.Length - 1 || rawCookie[pathIndex] == ';')
            return rawCookie;

        int endPathIndex = rawCookie.IndexOf(';', pathIndex);
        if (endPathIndex == -1)
            endPathIndex = rawCookie.Length;

        return rawCookie.Remove(pathIndex, endPathIndex - pathIndex);
    }

    /// <summary>
    /// Replaces trailing commas in a cookie string with a valid character.
    /// </summary>
    /// <param name="rawCookie">The raw cookie string</param>
    /// <returns>The cookie string with trailing commas replaced</returns>
    private static string ReplaceTrailingCommas(this string rawCookie)
    {
        if (!CommaEndingValue)
            return rawCookie;

        int equalIndex = rawCookie.IndexOf('=');
        if (equalIndex == -1 || equalIndex >= rawCookie.Length - 1)
            return rawCookie;

        int endValueIndex = rawCookie.IndexOf(';', equalIndex + 1);
        if (endValueIndex == -1)
            endValueIndex = rawCookie.Length - 1;

        int lastCharIndex = endValueIndex - 1;
        return rawCookie[lastCharIndex] != ','
            ? rawCookie
            : rawCookie.Remove(lastCharIndex, 1).Insert(lastCharIndex, "%2C");
    }

    /// <summary>
    /// Corrects the expire year of a cookie string.
    /// </summary>
    /// <param name="rawCookie">The raw cookie string</param>
    /// <returns>The cookie string with the expire year corrected</returns>
    private static string CorrectExpireYear(this string rawCookie)
    {
        var startIndex = rawCookie.IndexOf(expireKey, StringComparison.OrdinalIgnoreCase);
        if (startIndex == -1)
            return rawCookie;
        startIndex += expireKey.Length;

        var endIndex = rawCookie.IndexOf(';', startIndex);
        if (endIndex == -1)
            endIndex = rawCookie.Length;

        var expired = rawCookie.Substring(startIndex, endIndex - startIndex);

        int invalidYearIndex = expired.IndexOf(invalidYear, StringComparison.Ordinal);
        if (invalidYearIndex == -1)
            return rawCookie;
        invalidYearIndex += startIndex + invalidYear.Length - 1;

        return rawCookie.Remove(invalidYearIndex, 1).Insert(invalidYearIndex, "8");
    }
    #endregion
}
