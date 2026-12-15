using System.Drawing;

namespace SilverBullet.Extras;

/// <summary>
/// Represents a single entry in the application log. It holds the message, severity, timestamp,
/// source category, and structured data for a logging event created by an <see cref="ILogger"/> implementation.
/// </summary>
public interface ILogEntry
{
    #region Properties
    /// <summary>
    /// Gets or sets the primary message text of the log entry.
    /// This corresponds to the message parameter of the <see cref="ILogger"/> log methods.
    /// </summary>
    string Message { get; set; }

    /// <summary>
    /// Gets or sets the color associated with this log entry, typically for UI display.
    /// The color is often derived from <see cref="Level"/>.
    /// </summary>
    Color Color { get; set; }

    /// <summary>
    /// Gets the timestamp when the log entry was created.
    /// It is set automatically when the entry is generated.
    /// </summary>
    DateTime Time { get; }

    /// <summary>
    /// Gets or sets the severity level of the log entry.
    /// This corresponds to the <see cref="LogLevel"/> parameter of the <see cref="ILogger"/> log methods.
    /// Common values include Debug, Info, Warning, Error, and Critical.
    /// </summary>
    LogLevel Level { get; set; }

    /// <summary>
    /// Gets or sets the name of the component or category that generated this log entry.
    /// This corresponds to the category name of <see cref="ILogger"/>, which helps filter logs by component.
    /// </summary>
    string CategoryName { get; set; }

    /// <summary>
    /// Gets or sets the key-value pairs that provide structured data and context for the log event.
    /// This corresponds to the args parameter of the <see cref="ILogger"/> log methods.
    /// A common key is <c>"Exception"</c> for exception details, but any contextual value can be stored.
    /// Example: new Dictionary&lt;string, object&gt; { ["UserId"] = 123, ["Action"] = "Login", ["Success"] = true }
    /// </summary>
    Dictionary<string, object> Additional { get; set; }
    #endregion
}
