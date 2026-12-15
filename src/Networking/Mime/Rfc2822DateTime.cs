using System.Globalization;
using System.Text.RegularExpressions;

namespace SilverBullet.Extras;

/// <summary>
/// Provides robust functionality for parsing RFC 2822 formatted date-time strings.
/// This class handles various formats, timezones, comments, and whitespace variations.
/// </summary>
public static class Rfc2822DateTime
{
    #region Fields
    // Pre-compiled regexes avoid the cost of compiling them on every call.
    private static readonly Regex _commentsRegex = new(@"(\((?>\((?<C>)|\)(?<-C>)|.?)*(?(C)(?!))\))", RegexOptions.Compiled);
    private static readonly Regex _whitespaceRegex = new(@"\s+", RegexOptions.Compiled);
    private static readonly Regex _spacesAroundColonRegex = new(@"\s*:\s*", RegexOptions.Compiled);
    private static readonly Regex _oldTimezoneRegex = new(RegexPatternUtils.OldTimezoneComponent, RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
    private static readonly Regex _newTimezoneRegex = new(RegexPatternUtils.NewTimezoneComponent, RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex _anyDateRegex = new(RegexPatternUtils.AnyDate, RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
    private static readonly Regex _specialCaseRegex = new($@"{RegexPatternUtils.WeekdayComponent} +{RegexPatternUtils.MonthComponent} +{RegexPatternUtils.DayComponent} +{RegexPatternUtils.TimeComponent} +{RegexPatternUtils.YearComponent} +\({RegexPatternUtils.TimeZoneAbbreviation}\)", RegexOptions.Compiled);
    #endregion

    #region Properties
    /// <summary>
    /// Gets or sets custom DateTime formats. These will be tried first before falling back to the default RFC 2822 parsing logic.
    /// Formats should be specified according to MSDN standards. See: http://msdn.microsoft.com/en-us/library/8kb3ddd4%28v=vs.110%29.aspx
    /// </summary>
    public static string[]? CustomDateTimeFormats { get; set; }
    #endregion

    #region Methods
    /// <summary>
    /// Converts a string in RFC 2822 format into a UTC <see cref="DateTime"/> object.
    /// </summary>
    /// <param name="input">The date string to convert.</param>
    /// <returns>
    /// A valid <see cref="DateTime"/> object in UTC.
    /// If <paramref name="input"/> cannot be parsed, an <see cref="ArgumentException"/> is thrown.
    /// </returns>
    /// <exception cref="ArgumentNullException">If <paramref name="input"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">If the <paramref name="input"/> could not be parsed into a <see cref="DateTime"/> object.</exception>
    public static DateTime StringToDate(string input)
    {
        ThrowHelper.ThrowIfNull(input, nameof(input));

        // Normalize input by removing comments, fixing special cases, and reducing whitespace.
        string cleanInput = FixSpecialCases(input);
        cleanInput = StripCommentsAndExcessWhitespace(cleanInput);

        try
        {
            DateTime dateTime = ExtractDateTime(cleanInput);

            // A MinValue would indicate an unhandled parsing failure, which we treat as an error.
            if (dateTime == DateTime.MinValue)
                throw new ArgumentException("Failed to extract a valid date from the input string.");

            // This is an optional sanity check.
            ValidateDayNameIfAny(dateTime, cleanInput);

            // Apply timezone offset to get the final UTC time.
            return AdjustTimezone(dateTime, cleanInput);
        }
        catch (FormatException e)
        {
            // Preserve the original exception as the inner exception.
            throw new ArgumentException($"Could not parse date. Input was: \"{input}\"", e);
        }
    }

    // --- Helpers ---
    /// <summary>
    /// Adjusts the <see cref="DateTime"/> object according to the timezone specified in the input string.
    /// </summary>
    /// <param name="dateTime">The date to adjust (assumed to be parsed without timezone info).</param>
    /// <param name="dateInput">The cleaned input string where the timezone is located.</param>
    /// <returns>A new <see cref="DateTime"/> object in UTC.</returns>
    private static DateTime AdjustTimezone(DateTime dateTime, string dateInput)
    {
        int lastSpaceIndex = dateInput.LastIndexOf(' ');
        if (lastSpaceIndex < 0) return new DateTime(dateTime.Ticks, DateTimeKind.Utc); // No timezone found, assume UTC.

        string lastPart = dateInput.Substring(lastSpaceIndex + 1);

        lastPart = _oldTimezoneRegex.Replace(lastPart, TimezoneMatchEvaluator);

        Match match = _newTimezoneRegex.Match(lastPart);
        if (match.Success)
        {
            int hours = int.Parse(match.Groups["hours"].Value, CultureInfo.InvariantCulture);
            int minutes = int.Parse(match.Groups["minutes"].Value, CultureInfo.InvariantCulture);

            // The timezone is the offset FROM UTC, so the offset carries the sign of the input.
            // +0200 is 2 hours ahead of UTC; -0500 is 5 hours behind UTC.
            TimeSpan offset = new(hours, minutes, 0);
            if (match.Value[0] == '-')
            {
                offset = offset.Negate();
            }

            // DateTimeOffset converts the local time to UTC by subtracting the offset.
            return new DateTimeOffset(dateTime, offset).UtcDateTime;
        }

        DefaultLogger.Logger?.Log(LogLevel.Debug, $"No valid timezone found in date: {dateInput}. Assuming UTC.");
        return new DateTime(dateTime.Ticks, DateTimeKind.Utc);
    }

    /// <summary>
    /// Converts obsolete timezone abbreviations (e.g., "PST", "GMT", "A") to a standard +/-hhmm format.
    /// </summary>
    /// <param name="match">The regex match found.</param>
    /// <returns>The standardized timezone offset string.</returns>
    private static string TimezoneMatchEvaluator(Match match)
    {
        return match.Value.ToUpperInvariant() switch
        {
            // Military Timezones
            "A" => "+0100",
            "B" => "+0200",
            "C" => "+0300",
            "D" => "+0400",
            "E" => "+0500",
            "F" => "+0600",
            "G" => "+0700",
            "H" => "+0800",
            "I" => "+0900",
            "K" => "+1000",
            "L" => "+1100",
            "M" => "+1200",
            "N" => "-0100",
            "O" => "-0200",
            "P" => "-0300",
            "Q" => "-0400",
            "R" => "-0500",
            "S" => "-0600",
            "T" => "-0700",
            "U" => "-0800",
            "V" => "-0900",
            "W" => "-1000",
            "X" => "-1100",
            "Y" => "-1200",

            // Standard Timezones
            "Z" or "UT" or "GMT" => "+0000",

            // US Timezones
            "EDT" => "-0400",
            "EST" => "-0500",
            "CDT" => "-0500",
            "CST" => "-0600",
            "MDT" => "-0600",
            "MST" => "-0700",
            "PDT" => "-0700",
            "PST" => "-0800",

            // EU Timezones
            "MSK" => "+0300", // Note: MSK is UTC+3 as of 2014

            _ => throw new ArgumentException($"Unexpected timezone abbreviation: {match.Value}")
        };
    }

    /// <summary>
    /// Extracts the core date and time parts from the input string, ignoring timezone.
    /// </summary>
    /// <param name="input">The cleaned date input string.</param>
    /// <returns>The parsed <see cref="DateTime"/> object, with Kind set to Unspecified.</returns>
    private static DateTime ExtractDateTime(string input)
    {
        // Try parsing with custom formats first, if any are provided.
        string[]? customFormats = CustomDateTimeFormats;
        if (customFormats != null && customFormats.Length > 0)
        {
            // Strip the timezone before custom parsing.
            int lastSpaceIndex = input.LastIndexOf(' ');
            if (lastSpaceIndex > -1)
            {
                string lastPart = input.Substring(lastSpaceIndex + 1);
                string tempLastPart = _oldTimezoneRegex.Replace(lastPart, TimezoneMatchEvaluator);
                if (_newTimezoneRegex.IsMatch(tempLastPart))
                {
                    string datePartOnly = input.Substring(0, lastSpaceIndex).Trim();
                    if (DateTime.TryParseExact(datePartOnly, customFormats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime customDate))
                    {
                        DefaultLogger.Logger?.Log(LogLevel.Debug, $"Successfully parsed date \"{input}\" using a custom format.");
                        return customDate;
                    }
                }
            }
        }

        // Fallback to the general RFC 2822 date format.
        Match match = _anyDateRegex.Match(input);
        if (match.Success)
        {
            if (DateTime.TryParse(match.Value, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime parsedDate))
            {
                return parsedDate;
            }
        }

        throw new FormatException($"The given date string '{input}' could not be parsed into a DateTime object.");
    }

    /// <summary>
    /// Strips RFC 2822 comments and reduces all whitespace to single spaces.
    /// </summary>
    /// <param name="input">The raw input string.</param>
    /// <returns>A normalized string with comments and excess whitespace removed.</returns>
    private static string StripCommentsAndExcessWhitespace(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;

        // Chain normalization steps.
        string result = _commentsRegex.Replace(input, string.Empty);    // Remove comments
        result = _spacesAroundColonRegex.Replace(result, ":");          // Normalize "10 : 00" to "10:00"
        result = _whitespaceRegex.Replace(result, " ");                 // Collapse all whitespace to single spaces

        return result.Trim();
    }

    /// <summary>
    /// Validates that the day name in the date string (e.g., "Mon") matches the parsed date's day of the week.
    /// </summary>
    private static void ValidateDayNameIfAny(DateTime dateTime, string dateInput)
    {
        if (dateInput.Length >= 4 && dateInput[3] == ',')
        {
            string dayNameFromInput = dateInput.Substring(0, 3);
            string expectedDayName = dateTime.ToString("ddd", CultureInfo.InvariantCulture);

            if (!dayNameFromInput.Equals(expectedDayName, StringComparison.OrdinalIgnoreCase))
            {
                DefaultLogger.Logger?.Log(LogLevel.Warning, $"Day name mismatch. Input said '{dayNameFromInput}' but date was a '{expectedDayName}'. Input: \"{dateInput}\"");
            }
        }
    }

    /// <summary>
    /// Fixes a specific non-standard date format like "Tue Feb 18 10:23:30 2014 (MSK)".
    /// Text outside the matched section is kept unchanged.
    /// </summary>
    private static string FixSpecialCases(string inputDate)
    {
        return _specialCaseRegex.Replace(inputDate, match =>
        {
            // Re-order to a more standard format: "18 Feb 2014 10:23:30 MSK"
            return $"{match.Groups["day"].Value} {match.Groups["month"].Value} {match.Groups["year"].Value} {match.Groups["time"].Value} {match.Groups["timeZone"].Value}";
        }, 1);
    }
    #endregion
}
