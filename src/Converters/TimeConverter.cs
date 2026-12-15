using System.Globalization;

namespace SilverBullet.Extras;

/// <summary>
/// Provides methods to work with dates and times.
/// </summary>
public static class TimeConverter
{
    #region Constants
    /// <summary>
    /// Represents the string literal name of the <see cref="ToUnixTime"/> method.
    /// Useful for reflection, dynamic invocation, or expression trees.
    /// </summary>
    public const string ToUnixTimeMethodName = "ToUnixTime";

    /// <summary>
    /// Represents the string literal name of the <see cref="FromUnixTime"/> method.
    /// Useful for reflection, dynamic invocation, or expression trees.
    /// </summary>
    public const string FromUnixTimeMethodName = "FromUnixTime";

    // Unspecified dates represent UTC; local dates must be converted before comparing ticks.
    private static DateTime AsUtc(DateTime value) => value.Kind == DateTimeKind.Local
        ? value.ToUniversalTime() : DateTime.SpecifyKind(value, DateTimeKind.Utc);
    private static readonly DateTime UnixEpoch = new(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);

    // Set the cached culture once; CultureInfo creation is not free and these are used on every call.
    private static readonly CultureInfo EnglishUs = new("en-US");
    private static readonly CultureInfo PersianCulture = CreatePersianCulture();
    #endregion

    #region Methods
    /// <summary>
    /// Converts a DateTime to unix time seconds.
    /// </summary>
    /// <param name="dateTime">The DateTime to convert.</param>
    /// <returns>The seconds that passed since Jan 1st 1970.</returns>
    public static long ToUnixTimeSeconds(this DateTime dateTime)
    {
        return AsUtc(dateTime).Ticks / TimeSpan.TicksPerSecond - UnixEpoch.Ticks / TimeSpan.TicksPerSecond;
    }

    /// <summary>
    /// Converts a DateTime to unix time milliseconds.
    /// </summary>
    /// <param name="dateTime">The DateTime to convert.</param>
    /// <returns>The milliseconds that passed since Jan 1st 1970.</returns>
    public static long ToUnixTimeMilliseconds(this DateTime dateTime)
    {
        return AsUtc(dateTime).Ticks / TimeSpan.TicksPerMillisecond - UnixEpoch.Ticks / TimeSpan.TicksPerMillisecond;
    }

    /// <summary>
    /// Converts a DateTime to unix time microseconds.
    /// </summary>
    /// <param name="dateTime">The DateTime to convert.</param>
    /// <returns>The microseconds that passed since Jan 1st 1970.</returns>
    public static long ToUnixTimeMicroseconds(this DateTime dateTime)
    {
        // One microsecond is 10 ticks.
        return AsUtc(dateTime).Ticks / 10 - UnixEpoch.Ticks / 10;
    }

    /// <summary>
    /// Converts a DateTime to unix time nanoseconds.
    /// </summary>
    /// <param name="dateTime">The DateTime to convert.</param>
    /// <returns>The nanoseconds that passed since Jan 1st 1970.</returns>
    /// <exception cref="OverflowException">Thrown when the value does not fit in a <see cref="long"/>, which happens after the year 2262.</exception>
    public static long ToUnixTimeNanoseconds(this DateTime dateTime)
    {
        long ticks = AsUtc(dateTime).Ticks - UnixEpoch.Ticks;

        // One tick is 100 nanoseconds, so the multiplication is checked before it runs.
        ThrowHelper.ThrowIfOverflow(
            ticks > long.MaxValue / 100 || ticks < long.MinValue / 100,
            "The nanosecond value does not fit in a 64-bit integer.");

        return ticks * 100;
    }

    /// <summary>
    /// Converts a time string to a DateTime.
    /// </summary>
    /// <param name="time">The string to convert.</param>
    /// <param name="format">The format of <paramref name="time"/>.</param>
    /// <returns>The parsed DateTime.</returns>
    public static DateTime ToDateTime(this string time, string format)
    {
        return DateTime.ParseExact(time, format, EnglishUs, DateTimeStyles.AllowWhiteSpaces);
    }

    /// <summary>
    /// Converts a unix time to a DateTime.
    /// </summary>
    /// <param name="unixTime">The unix time in seconds or milliseconds.</param>
    /// <returns>The converted DateTime.</returns>
    public static DateTime ToDateTime(this double unixTime)
    {
        // Values below 1e10 are treated as seconds; they are scaled to milliseconds for AddMilliseconds.
        if (Math.Abs(unixTime) < 10000000000) unixTime *= 1000;
        return UnixEpoch.AddMilliseconds(unixTime).ToUniversalTime();
    }

    /// <summary>
    /// Converts a unix time to a universal DateTime.
    /// </summary>
    /// <param name="unixTime">The unix time in seconds, or in milliseconds when <paramref name="isMilliseconds"/> is <c>true</c>.</param>
    /// <param name="isMilliseconds">When <c>true</c>, <paramref name="unixTime"/> is in milliseconds.</param>
    /// <returns>The converted DateTime in UTC.</returns>
    /// <exception cref="OverflowException">Thrown when the seconds value cannot be scaled to milliseconds without overflow.</exception>
    public static DateTime ToDateTimeUtc(this long unixTime, bool isMilliseconds = false)
    {
        if (!isMilliseconds)
        {
            ThrowHelper.ThrowIfOverflow(
                unixTime > long.MaxValue / 1000 || unixTime < long.MinValue / 1000,
                "The seconds value cannot be converted to milliseconds without overflow.");

            unixTime *= 1000;
        }

        return UnixEpoch.AddMilliseconds(unixTime).ToUniversalTime();
    }

    /// <summary>
    /// Converts a DateTime to an ISO 8601 time string in the form "yyyy-MM-ddTHH:mm:ss.fffZ".
    /// </summary>
    /// <param name="dateTime">The DateTime to format.</param>
    /// <returns>The ISO 8601 time string.</returns>
    public static string ToISO8601(this DateTime dateTime)
    {
        // Literals are quoted so the format does not depend on which characters are format specifiers.
        return AsUtc(dateTime).ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// Converts a unix time in seconds to a DateTime.
    /// </summary>
    /// <param name="unixTime">The unix time in seconds.</param>
    /// <returns>The converted DateTime.</returns>
    public static DateTime FromUnixTimeSeconds(this long unixTime)
    {
        return UnixEpoch.AddSeconds(unixTime).ToUniversalTime();
    }

    /// <summary>
    /// Converts a unix time in milliseconds to a DateTime.
    /// </summary>
    /// <param name="unixTime">The unix time in milliseconds.</param>
    /// <returns>The converted DateTime.</returns>
    public static DateTime FromUnixTimeMilliseconds(this long unixTime)
    {
        return UnixEpoch.AddMilliseconds(unixTime).ToUniversalTime();
    }

    /// <summary>
    /// Converts a unix time in microseconds to a DateTime with microsecond precision.
    /// </summary>
    /// <param name="unixTime">The unix time in microseconds.</param>
    /// <returns>The converted DateTime.</returns>
    /// <exception cref="OverflowException">Thrown when the value cannot be scaled to ticks without overflow.</exception>
    public static DateTime FromUnixTimeMicroseconds(this long unixTime)
    {
        // One microsecond is 10 ticks, so the multiplication is checked before it runs.
        ThrowHelper.ThrowIfOverflow(
            unixTime > long.MaxValue / 10 || unixTime < long.MinValue / 10,
            "The microsecond value cannot be converted to ticks without overflow.");

        return UnixEpoch.AddTicks(unixTime * 10).ToUniversalTime();
    }

    /// <summary>
    /// Converts a unix time in nanoseconds to a DateTime with nanosecond precision.
    /// Sub-tick precision is lost, because one tick is 100 nanoseconds.
    /// </summary>
    /// <param name="unixTime">The unix time in nanoseconds.</param>
    /// <returns>The converted DateTime.</returns>
    public static DateTime FromUnixTimeNanoseconds(this long unixTime)
    {
        return UnixEpoch.AddTicks(unixTime / 100).ToUniversalTime();
    }

    /// <summary>
    /// Calculates a human-readable, relative time difference string (for example, "5 minutes ago")
    /// using the current UTC time as the reference point.
    /// </summary>
    /// <param name="date">The <see cref="DateTime"/> instance to evaluate.</param>
    /// <returns>A string describing how long ago the specified date was.</returns>
    public static string ToRelativeTime(this DateTime date)
    {
        return ToRelativeTime(date, DateTime.UtcNow);
    }

    /// <summary>
    /// Calculates a human-readable, relative time difference string between two <see cref="DateTime"/> values.
    /// </summary>
    /// <param name="old">The <see cref="DateTime"/> instance to evaluate (this).</param>
    /// <param name="now">The <see cref="DateTime"/> to compare against.</param>
    /// <returns>A string describing the time difference between <paramref name="old"/> and <paramref name="now"/>.</returns>
    public static string ToRelativeTime(this DateTime old, DateTime now)
    {
        // The absolute difference is used for every bucket, so a future date produces a positive magnitude.
        TimeSpan ts = TimeSpan.FromTicks(Math.Abs(now.Ticks - old.Ticks));
        double delta = ts.TotalSeconds;

        if (delta < 1 * TimeConstants.Minute)
            return ts.Seconds == 1 ? "one second ago" : ts.Seconds + " seconds ago";

        if (delta < 2 * TimeConstants.Minute)
            return "a minute ago";

        if (delta < 45 * TimeConstants.Minute)
            return ts.Minutes + " minutes ago";

        if (delta < 90 * TimeConstants.Minute)
            return "an hour ago";

        if (delta < 24 * TimeConstants.Hour)
            return ts.Hours == 1 ? "one hour ago" : ts.Hours + " hours ago";

        if (delta < 48 * TimeConstants.Hour)
            return "yesterday";

        if (delta < 30 * TimeConstants.Day)
            return ts.Days + " days ago";

        if (delta < 12 * TimeConstants.Month)
        {
            // Approximation: 30 days per month.
            int months = (int)Math.Floor(ts.Days / 30.0);
            return months <= 1 ? "one month ago" : months + " months ago";
        }

        // Approximation: 365 days per year.
        int years = (int)Math.Floor(ts.Days / 365.0);
        return years <= 1 ? "one year ago" : years + " years ago";
    }

    /// <summary>
    /// Converts a Gregorian date string to a Persian (Solar) date string using the specified format.
    /// The input is parsed with the invariant culture, so the result does not depend on the machine's locale.
    /// </summary>
    /// <param name="gregorianDate">The Gregorian date as a string, for example "2023-10-05".</param>
    /// <param name="format">The output format, for example "yyyy/MM/dd" or "dddd, dd MMMM yyyy".</param>
    /// <returns>The formatted Persian date string.</returns>
    public static string ToSolarDate(string gregorianDate, string format)
    {
        return ToSolarDate(Convert.ToDateTime(gregorianDate, CultureInfo.InvariantCulture), format);
    }

    /// <summary>
    /// Converts a Gregorian <see cref="DateTime"/> to a Persian (Solar) date string using the specified format.
    /// </summary>
    /// <param name="gregorianDate">The Gregorian <see cref="DateTime"/> to convert.</param>
    /// <param name="format">The output format, for example "yyyy/MM/dd" or "dddd, dd MMMM yyyy".</param>
    /// <returns>The formatted Persian date string.</returns>
    public static string ToSolarDate(this DateTime gregorianDate, string format)
    {
        return gregorianDate.ToString(format, PersianCulture);
    }

    /// <summary>
    /// Converts a DateTime to Unix time in the specified unit.
    /// </summary>
    /// <param name="dateTime">The DateTime to convert.</param>
    /// <param name="unit">The unit of time to return.</param>
    /// <returns>The Unix time in the specified unit.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="unit"/> is not a defined <see cref="TimeUnit"/> value.</exception>
    public static long ToUnixTime(this DateTime dateTime, TimeUnit unit)
    {
        switch (unit)
        {
            case TimeUnit.Seconds:
                return ToUnixTimeSeconds(dateTime);
            case TimeUnit.Milliseconds:
                return ToUnixTimeMilliseconds(dateTime);
            case TimeUnit.Microseconds:
                return ToUnixTimeMicroseconds(dateTime);
            case TimeUnit.Nanoseconds:
                return ToUnixTimeNanoseconds(dateTime);
            default:
                ThrowHelper.Throw<ArgumentException>("Invalid time unit specified.");
                // Throw never returns; this line only satisfies the compiler's return-path analysis.
                return default;
        }
    }

    /// <summary>
    /// Converts a unix time to a DateTime based on the specified unit.
    /// </summary>
    /// <param name="unixTime">The unix time in the specified unit.</param>
    /// <param name="unit">The unit of time for the conversion.</param>
    /// <returns>The converted DateTime.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="unit"/> is not a defined <see cref="TimeUnit"/> value.</exception>
    public static DateTime FromUnixTime(long unixTime, TimeUnit unit)
    {
        switch (unit)
        {
            case TimeUnit.Seconds:
                return FromUnixTimeSeconds(unixTime);
            case TimeUnit.Milliseconds:
                return FromUnixTimeMilliseconds(unixTime);
            case TimeUnit.Microseconds:
                return FromUnixTimeMicroseconds(unixTime);
            case TimeUnit.Nanoseconds:
                return FromUnixTimeNanoseconds(unixTime);
            default:
                ThrowHelper.Throw<ArgumentException>("Invalid time unit specified.");
                // Throw never returns; this line only satisfies the compiler's return-path analysis.
                return default;
        }
    }

    /// <summary>
    /// Builds the Persian culture with the Persian calendar set explicitly.
    /// </summary>
    /// <returns>A cloned <see cref="CultureInfo"/> for fa-IR that uses <see cref="PersianCalendar"/>.</returns>
    private static CultureInfo CreatePersianCulture()
    {
        // Clone so the shared fa-IR instance is not modified.
        CultureInfo culture = (CultureInfo)CultureInfo.GetCultureInfo("fa-IR").Clone();
        culture.DateTimeFormat.Calendar = new PersianCalendar();
        return culture;
    }
    #endregion
}
