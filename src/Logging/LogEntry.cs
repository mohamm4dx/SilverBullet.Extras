using System.Drawing;

namespace SilverBullet.Extras;

/// <summary>
/// Represents a single log entry that implements <see cref="ILogEntry"/>.
/// Each constructor sets the timestamp to the current UTC time and initializes <see cref="Additional"/>.
/// When no color is supplied, a default color is chosen from the log level.
/// </summary>
public sealed class LogEntry : ILogEntry
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="LogEntry"/> class with empty text and no level-based color.
    /// The timestamp is set to the current UTC time and <see cref="Additional"/> is initialized.
    /// </summary>
    public LogEntry()
    {
        Message = string.Empty;
        CategoryName = string.Empty;
        Time = DateTime.UtcNow;
        Additional = new();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LogEntry"/> class with the level, message, and category.
    /// A default color is assigned from the log level, and <see cref="Additional"/> is initialized.
    /// </summary>
    /// <param name="level">The severity level of the log entry.</param>
    /// <param name="message">The log message.</param>
    /// <param name="categoryName">The name of the logging category (e.g., the class name).</param>
    public LogEntry(LogLevel level, string message, string categoryName)
        : this(level, message, categoryName, GetDefaultColorForLevel(level), null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LogEntry"/> class with the level, message, category,
    /// and additional context data. A default color is assigned from the log level.
    /// </summary>
    /// <param name="level">The severity level of the log entry.</param>
    /// <param name="message">The log message.</param>
    /// <param name="categoryName">The name of the logging category (e.g., the class name).</param>
    /// <param name="additional">Key-value pairs with additional context for the log entry. A new dictionary is used when null.</param>
    public LogEntry(LogLevel level, string message, string categoryName, Dictionary<string, object>? additional)
        : this(level, message, categoryName, GetDefaultColorForLevel(level), additional)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LogEntry"/> class with the level, message, category,
    /// and a custom color. <see cref="Additional"/> is initialized.
    /// </summary>
    /// <param name="level">The severity level of the log entry.</param>
    /// <param name="message">The log message.</param>
    /// <param name="categoryName">The name of the logging category (e.g., the class name).</param>
    /// <param name="color">The color for this entry, which overrides the default color for the level.</param>
    public LogEntry(LogLevel level, string message, string categoryName, Color color)
        : this(level, message, categoryName, color, null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="LogEntry"/> class with every field supplied.
    /// This is the constructor that the other overloads delegate to.
    /// </summary>
    /// <param name="level">The severity level of the log entry.</param>
    /// <param name="message">The log message.</param>
    /// <param name="categoryName">The name of the logging category (e.g., the class name).</param>
    /// <param name="color">The color for this entry, which overrides the default color for the level.</param>
    /// <param name="additional">Key-value pairs with additional context for the log entry. A new dictionary is used when null.</param>
    public LogEntry(LogLevel level, string message, string categoryName, Color color, Dictionary<string, object>? additional)
    {
        Time = DateTime.UtcNow;
        Level = level;
        Message = message;
        CategoryName = categoryName;
        Color = color;
        Additional = additional ?? new();
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets or sets the primary message text of the log entry.
    /// </summary>
    public string Message { get; set; }

    /// <summary>
    /// Gets or sets the color associated with this log entry, typically for UI display.
    /// </summary>
    public Color Color { get; set; }

    /// <summary>
    /// Gets or sets the timestamp of the log entry in UTC. It is set when the instance is created.
    /// </summary>
    public DateTime Time { get; set; }

    /// <summary>
    /// Gets or sets the severity level of the log entry.
    /// </summary>
    public LogLevel Level { get; set; }

    /// <summary>
    /// Gets or sets the name of the component or category that generated this log entry.
    /// </summary>
    public string CategoryName { get; set; }

    /// <summary>
    /// Gets or sets the key-value pairs that provide structured data and context.
    /// The constructors initialize this to a non-null dictionary.
    /// </summary>
    public Dictionary<string, object> Additional { get; set; }
    #endregion

    #region Methods
    /// <summary>
    /// Determines the default display color for a log level.
    /// </summary>
    /// <param name="level">The log level.</param>
    /// <returns>The <see cref="Color"/> associated with the log level.</returns>
    private static Color GetDefaultColorForLevel(LogLevel level)
    {
        return level switch
        {
            LogLevel.Debug => Color.Gray,
            LogLevel.Info => Color.DodgerBlue,
            LogLevel.Warning => Color.Orange,
            LogLevel.Error => Color.Red,
            LogLevel.Critical => Color.DarkRed,
            _ => Color.White
        };
    }
    #endregion
}
