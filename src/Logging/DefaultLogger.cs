namespace SilverBullet.Extras;

/// <summary>
/// A global facade that routes all logging operations within the assembly through one <see cref="ILogger"/>.
/// The logger can be replaced at runtime through <see cref="SetLog(ILogger)"/>.
/// </summary>
public static class DefaultLogger
{
    #region Constructor
    static DefaultLogger()
    {
        string assemblyName = typeof(DefaultLogger).Assembly.GetName().Name ?? "SilverBullet";
        _logger = new TraceLogger(assemblyName);
    }
    #endregion

    #region Fields
    // Volatile so a logger replaced by SetLog is visible to other threads without extra locking.
    private static volatile ILogger _logger;
    #endregion

    #region Properties
    /// <summary>
    /// Gets the logger used by all logging methods in the assembly. By default, this is a <see cref="TraceLogger"/>.
    /// </summary>
    public static ILogger Logger => _logger;
    #endregion

    #region Methods
    /// <summary>
    /// Replaces the logger used by all logging methods in the assembly.
    /// The new logger is visible to other threads immediately after this call returns.
    /// </summary>
    /// <param name="newLogger">The logger instance that receives all log messages.</param>
    /// <exception cref="ArgumentNullException">
    /// Thrown when <paramref name="newLogger"/> is <see langword="null"/>.
    /// To disable logging, pass a no-op logger instead of <see langword="null"/>.
    /// </exception>
    public static void SetLog(ILogger newLogger)
    {
        ThrowHelper.ThrowIfNull(newLogger, nameof(newLogger));

        _logger = newLogger;
    }
    #endregion
}
