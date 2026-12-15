namespace SilverBullet.Extras;

/// <summary>
/// A static utility class containing globally accessible, read-only constant values
/// that define key time intervals (in seconds) for standardized calculations
/// throughout the application logic.
/// </summary>
public static class TimeConstants
{
    #region Constants
    /// <summary>
    /// Represents one second in time units.
    /// </summary>
    public const int Second = 1;

    /// <summary>
    /// Represents one minute in seconds (60 seconds).
    /// </summary>
    public const int Minute = 60 * Second;

    /// <summary>
    /// Represents one hour in seconds (60 minutes).
    /// </summary>
    public const int Hour = 60 * Minute;

    /// <summary>
    /// Represents one day in seconds (24 hours).
    /// </summary>
    public const int Day = 24 * Hour;

    /// <summary>
    /// Represents an approximate month in seconds (30 days). Used for generic time calculations where precision is not critical.
    /// </summary>
    public const int Month = 30 * Day;
    #endregion
}
