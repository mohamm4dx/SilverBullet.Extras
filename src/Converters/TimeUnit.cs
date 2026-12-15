namespace SilverBullet.Extras;

/// <summary>
/// Represents the different units of time that can be used for Unix time calculations.
/// This enumeration provides various time units to facilitate conversions and calculations
/// involving Unix timestamps, enhancing clarity and usability in time-related operations.
/// </summary>
public enum TimeUnit
{
    #region Values
    /// <summary>
    /// Represents time measured in seconds.
    /// This unit is the standard for Unix time,
    /// commonly used in calculations and comparisons.
    /// </summary>
    Seconds,

    /// <summary>
    /// Represents time measured in milliseconds.
    /// This unit is useful for more granular time measurements,
    /// particularly in high-precision applications.
    /// One second is equal to 1000 milliseconds.
    /// </summary>
    Milliseconds,

    /// <summary>
    /// Represents time measured in microseconds.
    /// This unit is another level of precision,
    /// allowing the measurement of time in millionths of a second.
    /// One millisecond is equal to 1000 microseconds.
    /// </summary>
    Microseconds,

    /// <summary>
    /// Represents time measured in nanoseconds.
    /// This unit allows for extremely precise measurements,
    /// useful in scientific and computational contexts where micro-level timing is critical.
    /// One microsecond is equal to 1000 nanoseconds.
    /// </summary>
    Nanoseconds,
    #endregion
}
