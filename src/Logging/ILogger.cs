namespace SilverBullet.Extras;

/// <summary>
/// Defines methods for logging structured messages with different severity levels, event IDs, and scopes.
/// </summary>
public interface ILogger
{
    #region Properties
    /// <summary>
    /// Gets the optional prefix that is applied to log messages.
    /// </summary>
    string? Prefix { get; }
    #endregion

    #region Methods
    /// <summary>
    /// Checks whether logging is enabled for the specified log level.
    /// </summary>
    /// <param name="logLevel">The level to check.</param>
    /// <returns>true if logging is enabled; otherwise, false.</returns>
    bool IsEnabled(LogLevel logLevel);

    /// <summary>
    /// Begins a logical operation scope. Log entries written within the scope can include the provided state.
    /// </summary>
    /// <typeparam name="TState">The type of the state object.</typeparam>
    /// <param name="state">The identifier for the scope.</param>
    /// <returns>An <see cref="IDisposable"/> that ends the logical operation scope when disposed.</returns>
    IDisposable BeginScope<TState>(TState state);

    /// <summary>
    /// Writes a log entry at the specified log level. This is the core method for structured logging.
    /// </summary>
    /// <param name="logLevel">The level at which the entry is written.</param>
    /// <param name="eventId">The identifier of the event.</param>
    /// <param name="state">The object to be written. It can be a primitive type or a complex object.</param>
    /// <param name="exception">The exception related to this log entry, or null.</param>
    /// <param name="formatter">Creates the message string from the state and exception.</param>
    void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter);

    /// <summary>
    /// Logs a message using the provided log entry.
    /// </summary>
    /// <param name="logEntry">The log entry that contains all information about the log event.</param>
    void Log(ILogEntry logEntry);

    /// <summary>
    /// Logs a simple message at the specified log level, with an optional related exception.
    /// </summary>
    /// <param name="level">The severity level of the log entry.</param>
    /// <param name="message">The log message.</param>
    /// <param name="innerException">The exception related to this log entry, or null.</param>
    void Log(LogLevel level, string message, Exception? innerException = null);
    #endregion
}

/// <summary>
/// A generic logger interface whose category name is derived from the type name of <typeparamref name="TCategoryName"/>.
/// It associates logs with a specific class or component.
/// </summary>
/// <typeparam name="TCategoryName">The type whose name is used as the logger category name.</typeparam>
public interface ILogger<out TCategoryName> : ILogger
{
}
