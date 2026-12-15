namespace SilverBullet.Extras;

/// <summary>
/// How critical a log entry is.
/// </summary>
public enum LogLevel
{
    #region Values
    /// <summary>An informational message.</summary>
    Info,

    /// <summary>A warning message.</summary>
    Warning,

    /// <summary>An error message.</summary>
    Error,

    /// <summary>A critical message indicating a severe failure or system crash.</summary>
    Critical,

    /// <summary>A debug message used for development and troubleshooting.</summary>
    Debug
    #endregion
}
