namespace SilverBullet.Extras;

/// <summary>
/// Defines the regular expression patterns shared across the application.
/// Thread-safe: contains only compile-time constants.
/// </summary>
public static class RegexPatternUtils
{
    #region Constants
    // --- Timezone Patterns ---

    /// <summary>
    /// Matches old timezone abbreviations such as UTC, GMT, EST, and PDT.
    /// </summary>
    /// <value>A non-capturing alternation pattern.</value>
    // Non-capturing group keeps the alternation from splitting an enclosing pattern.
    public const string OldTimezoneComponent = @"(?:UT|GMT|EST|EDT|CST|CDT|MST|MDT|PST|PDT|MSK|[A-I]|[K-Y]|Z)";

    /// <summary>
    /// Matches numeric timezone offsets such as +0100 or -0400.
    /// </summary>
    /// <value>A pattern with named groups <c>hours</c> and <c>minutes</c>.</value>
    public const string NewTimezoneComponent = @"[\+-](?<hours>\d\d)(?<minutes>\d\d)";

    /// <summary>
    /// Matches a three-letter timezone abbreviation. Used in FixSpecialCases.
    /// </summary>
    /// <value>A pattern with named group <c>timeZone</c>.</value>
    public const string TimeZoneAbbreviation = @"(?<timeZone>[A-Z]{3})";

    // --- Date/Time ---

    /// <summary>
    /// Matches a year of two or four digits, such as 1997 or 97.
    /// </summary>
    /// <value>A pattern matching <c>\d\d\d\d</c> or <c>\d\d</c>.</value>
    public const string Year = @"(\d\d\d\d|\d\d)";

    /// <summary>
    /// Matches a time in HH:MM or HH:MM:SS format.
    /// </summary>
    /// <value>A pattern allowing one or two digit hours and minutes.</value>
    public const string Time = @"\d?\d:\d?\d(:\d?\d)?";

    /// <summary>
    /// Matches an abbreviated weekday name (Mon through Sun).
    /// </summary>
    /// <value>A pattern with named group <c>weekDay</c>.</value>
    public const string WeekdayComponent = "(?<weekDay>Mon|Tue|Wed|Thu|Fri|Sat|Sun)";

    /// <summary>
    /// Matches a month name made of ASCII letters.
    /// </summary>
    /// <value>A pattern with named group <c>month</c>.</value>
    public const string MonthComponent = @"(?<month>[A-Za-z]+)";

    /// <summary>
    /// Matches a day of the month, one or two digits.
    /// </summary>
    /// <value>A pattern with named group <c>day</c>.</value>
    public const string DayComponent = @"(?<day>\d?\d)";

    /// <summary>
    /// Matches a four-digit year. Used in FixSpecialCases.
    /// </summary>
    /// <value>A pattern with named group <c>year</c>.</value>
    public const string YearComponent = @"(?<year>\d\d\d\d)";

    /// <summary>
    /// Matches a time in HH:MM or HH:MM:SS format. Used in FixSpecialCases.
    /// </summary>
    /// <value>A pattern with named group <c>time</c>.</value>
    public const string TimeComponent = @"(?<time>\d?\d:\d?\d(:\d?\d)?)";

    /// <summary>
    /// Matches dates such as "21 Nov 1997 09:55:06".
    /// </summary>
    /// <value>A pattern combining <see cref="Year"/> and <see cref="Time"/>.</value>
    public const string ValidDate = @"\d\d? .+ " + Year + " " + Time;

    /// <summary>
    /// Matches dates with unpadded parts such as "2012-1-1 12:30".
    /// </summary>
    /// <value>A pattern combining <see cref="Year"/> and <see cref="Time"/>.</value>
    public const string InvalidDate = Year + @"-\d?\d-\d?\d " + Time;

    /// <summary>
    /// Matches dashed dates such as "08-May-2012 16:52:30".
    /// </summary>
    /// <value>A pattern combining <see cref="Year"/> and <see cref="Time"/>.</value>
    public const string DashedDate = @"\d\d?-[A-Za-z]{3}-" + Year + " " + Time;

    /// <summary>
    /// Matches any of the three supported date formats.
    /// </summary>
    /// <value>An alternation of <see cref="ValidDate"/>, <see cref="InvalidDate"/>, and <see cref="DashedDate"/>.</value>
    // Concatenation keeps this a constant on C# 8 and 9; interpolated constant strings need C# 10.
    public const string AnyDate = "(" + ValidDate + ")|(" + InvalidDate + ")|(" + DashedDate + ")";

    // --- String Normalization ---

    /// <summary>
    /// Matches one or more whitespace characters. Replace each match with a single space.
    /// </summary>
    /// <value>A pattern matching <c>\s+</c>.</value>
    public const string Whitespace = @"\s+";

    /// <summary>
    /// Matches leading whitespace at the start of the input.
    /// </summary>
    /// <value>A pattern anchored at the start of the input.</value>
    public const string LeadingWhitespace = @"^\s+";

    /// <summary>
    /// Matches trailing whitespace at the end of the input.
    /// </summary>
    /// <value>A pattern anchored at the end of the input.</value>
    public const string TrailingWhitespace = @"\s+$";

    /// <summary>
    /// Matches optional spaces around a colon, such as "22: 33 : 44".
    /// </summary>
    /// <value>A pattern matching a colon with up to one space on each side.</value>
    public const string SpacesAroundColon = @" ?: ?";
    #endregion
}
