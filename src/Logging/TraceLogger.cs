using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace SilverBullet.Extras;

/// <summary>
/// Writes log entries to <see cref="Trace"/> as structured JSON.
/// Scope properties are merged into each entry, with inner scopes overriding outer ones.
/// </summary>
public sealed class TraceLogger : ILogger
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="TraceLogger"/> class with the default category name.
    /// </summary>
    public TraceLogger()
    {
        _categoryName = nameof(TraceLogger);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TraceLogger"/> class with a specified prefix.
    /// </summary>
    /// <param name="prefix">An optional prefix included in each log entry, or <see langword="null"/>.</param>
    public TraceLogger(string? prefix) : this()
    {
        Prefix = prefix;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TraceLogger"/> class with a specified prefix and category name.
    /// </summary>
    /// <param name="prefix">An optional prefix included in each log entry, or <see langword="null"/>.</param>
    /// <param name="categoryName">The category name written to each log entry.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="categoryName"/> is null, empty, or whitespace.</exception>
    public TraceLogger(string? prefix, string categoryName)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(categoryName);

        Prefix = prefix;
        _categoryName = categoryName;
    }
    #endregion

    #region Fields
    private readonly string _categoryName;

    // Created once because JsonSerializerOptions caches type metadata and is expensive to build per entry.
    // UnsafeRelaxedJsonEscaping keeps non-ASCII text (for example Persian) readable instead of \u-escaping it.
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    // Each scope is an immutable node, so asynchronous child contexts cannot change the parent's chain.
    private readonly AsyncLocal<ScopeNode?> _currentScope = new();
    #endregion

    #region Properties
    /// <summary>
    /// Gets or sets an optional prefix that is included in each structured log entry.
    /// </summary>
    public string? Prefix { get; set; }

    /// <summary>
    /// Gets or sets a value indicating whether logging is enabled for this instance. The default is <see langword="true"/>.
    /// </summary>
    public bool LogEnabled { get; set; } = true;

    /// <summary>
    /// Gets or sets the lowest level that is written. Lower levels are ignored. The default is <see cref="LogLevel.Debug"/>.
    /// </summary>
    public LogLevel MinimumLevel { get; set; } = LogLevel.Debug;
    #endregion

    #region Methods
    // --- Logging ---
    /// <summary>
    /// Determines whether an entry at <paramref name="logLevel"/> would be written.
    /// </summary>
    /// <param name="logLevel">The log level to check.</param>
    /// <returns><see langword="true"/> when logging is enabled and the level is at or above <see cref="MinimumLevel"/>; otherwise <see langword="false"/>.</returns>
    public bool IsEnabled(LogLevel logLevel)
    {
        return LogEnabled && logLevel >= MinimumLevel;
    }

    /// <summary>
    /// Begins a logical operation scope. Its properties are added to every entry written while the scope is active.
    /// </summary>
    /// <typeparam name="TState">The type of the scope state.</typeparam>
    /// <param name="state">The scope state. When <see langword="null"/>, the returned scope changes nothing.</param>
    /// <returns>An <see cref="IDisposable"/> that ends the scope when disposed.</returns>
    public IDisposable BeginScope<TState>(TState state)
    {
        ScopeNode? parent = _currentScope.Value;

        if (state is null)
        {
            return new Scope(this, parent);
        }

        _currentScope.Value = new ScopeNode(state, parent);
        return new Scope(this, parent);
    }

    /// <summary>
    /// Writes a log entry built from a state object and a formatter.
    /// </summary>
    /// <typeparam name="TState">The type of the state object.</typeparam>
    /// <param name="logLevel">The level of the entry.</param>
    /// <param name="eventId">The event identifier. It is written only when the identifier or its name is set.</param>
    /// <param name="state">The state object. When it is an <see cref="IEnumerable{T}"/> of key/value pairs, each pair becomes a property.</param>
    /// <param name="exception">The exception related to the entry, or <see langword="null"/>.</param>
    /// <param name="formatter">Creates the message from the state and exception.</param>
    public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
    {
        if (!IsEnabled(logLevel)) return;

        var properties = new Dictionary<string, object?>();

        if (state is IEnumerable<KeyValuePair<string, object?>> stateProperties)
        {
            foreach (var kvp in stateProperties)
            {
                properties[kvp.Key] = kvp.Value;
            }
        }
        else
        {
            properties["State"] = state;
        }

        if (eventId.Id != 0 || eventId.Name != null)
        {
            properties["EventId"] = eventId;
        }

        if (exception != null)
        {
            properties[nameof(Exception)] = exception;
        }

        WriteLog(logLevel, formatter(state, exception), properties);
    }

    /// <summary>
    /// Writes an entry from an <see cref="ILogEntry"/>.
    /// </summary>
    /// <param name="logEntry">The entry that holds the level, message, and additional data.</param>
    public void Log(ILogEntry logEntry)
    {
        if (!IsEnabled(logEntry.Level)) return;
        WriteLog(logEntry.Level, logEntry.Message, logEntry.Additional);
    }

    /// <summary>
    /// Writes an entry with a level, a message, and an optional exception.
    /// </summary>
    /// <param name="level">The severity of the entry.</param>
    /// <param name="message">The message to write.</param>
    /// <param name="innerException">The exception related to the entry, or <see langword="null"/>.</param>
    public void Log(LogLevel level, string message, Exception? innerException = null)
    {
        if (!IsEnabled(level)) return;

        Dictionary<string, object?>? additional = innerException is null
            ? null
            : new Dictionary<string, object?> { { nameof(Exception), innerException } };

        WriteLog(level, message, additional);
    }

    // --- Convenience ---
    /// <summary>
    /// Writes an entry at <see cref="LogLevel.Debug"/>.
    /// </summary>
    /// <param name="logEntry">The entry to write. Its level is overwritten.</param>
    public void LogDebug(ILogEntry logEntry)
    {
        logEntry.Level = LogLevel.Debug;
        Log(logEntry);
    }

    /// <summary>
    /// Writes an entry at <see cref="LogLevel.Info"/>.
    /// </summary>
    /// <param name="logEntry">The entry to write. Its level is overwritten.</param>
    public void LogInfo(ILogEntry logEntry)
    {
        logEntry.Level = LogLevel.Info;
        Log(logEntry);
    }

    /// <summary>
    /// Writes an entry at <see cref="LogLevel.Warning"/>.
    /// </summary>
    /// <param name="logEntry">The entry to write. Its level is overwritten.</param>
    public void LogWarning(ILogEntry logEntry)
    {
        logEntry.Level = LogLevel.Warning;
        Log(logEntry);
    }

    /// <summary>
    /// Writes an entry at <see cref="LogLevel.Error"/>.
    /// </summary>
    /// <param name="logEntry">The entry to write. Its level is overwritten.</param>
    public void LogError(ILogEntry logEntry)
    {
        logEntry.Level = LogLevel.Error;
        Log(logEntry);
    }

    /// <summary>
    /// Writes an entry at <see cref="LogLevel.Critical"/>.
    /// </summary>
    /// <param name="logEntry">The entry to write. Its level is overwritten.</param>
    public void LogCritical(ILogEntry logEntry)
    {
        logEntry.Level = LogLevel.Critical;
        Log(logEntry);
    }

    // --- Output ---
    /// <summary>
    /// Merges scope properties with <paramref name="additional"/>, serializes the entry, and writes it to <see cref="Trace"/>.
    /// </summary>
    /// <param name="logLevel">The level of the entry.</param>
    /// <param name="message">The message of the entry.</param>
    /// <param name="additional">Extra properties for this entry, or <see langword="null"/>.</param>
    private void WriteLog<TValue>(LogLevel logLevel, string? message, IEnumerable<KeyValuePair<string, TValue>>? additional = null)
    {
        var properties = GetPropertiesFromScopes();

        if (additional != null)
        {
            foreach (var prop in additional)
            {
                properties[prop.Key] = prop.Value;
            }
        }

        Exception? exception = null;
        if (properties.TryGetValue(nameof(Exception), out var exObj) && exObj is Exception ex)
        {
            exception = ex;
            properties.Remove(nameof(Exception));
        }

        var logEntry = new
        {
            Timestamp = DateTime.UtcNow,
            LogLevel = logLevel.ToString(),
            Category = _categoryName,
            Prefix = string.IsNullOrWhiteSpace(Prefix) ? null : Prefix,
            Message = message,
            Exception = exception?.ToString(),
            Properties = properties.Count > 0 ? properties : null
        };

        try
        {
            Trace.WriteLine(JsonSerializer.Serialize(logEntry, _jsonOptions));
        }
        catch (JsonException serializationError)
        {
            // Logging must not throw into the application, so the entry is written as plain text instead.
            Trace.WriteLine($"[{_categoryName}] {logLevel}: {message} (properties could not be serialized: {serializationError.Message})");
        }
    }

    /// <summary>
    /// Collects the properties of every active scope. Inner scopes override outer scopes with the same key.
    /// </summary>
    /// <returns>A dictionary that holds the merged properties of all active scopes.</returns>
    private Dictionary<string, object?> GetPropertiesFromScopes()
    {
        var properties = new Dictionary<string, object?>();

        // Walk from the innermost scope outward, then apply in reverse so inner values win.
        var scopeStates = new List<object>();
        for (ScopeNode? current = _currentScope.Value; current != null; current = current.Parent)
        {
            scopeStates.Add(current.State);
        }

        for (int i = scopeStates.Count - 1; i >= 0; i--)
        {
            object scopeState = scopeStates[i];

            if (scopeState is IEnumerable<KeyValuePair<string, object?>> dict)
            {
                foreach (var kvp in dict)
                {
                    properties[kvp.Key] = kvp.Value;
                }
            }
            else
            {
                properties[$"Scope_{scopeState.GetType().Name}"] = scopeState;
            }
        }

        return properties;
    }
    #endregion

    #region Nested Types
    /// <summary>
    /// An immutable node in the scope chain. Each node holds one scope state and a link to its parent.
    /// </summary>
    private sealed class ScopeNode
    {
        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ScopeNode"/> class.
        /// </summary>
        /// <param name="state">The state object of this scope.</param>
        /// <param name="parent">The enclosing scope, or <see langword="null"/> for the outermost scope.</param>
        public ScopeNode(object state, ScopeNode? parent)
        {
            State = state;
            Parent = parent;
        }
        #endregion

        #region Properties
        /// <summary>
        /// Gets the state object of this scope.
        /// </summary>
        public object State { get; }

        /// <summary>
        /// Gets the enclosing scope, or <see langword="null"/> for the outermost scope.
        /// </summary>
        public ScopeNode? Parent { get; }
        #endregion
    }

    /// <summary>
    /// Ends a logical scope when disposed by restoring the parent scope.
    /// A second call to <see cref="Dispose(bool)"/> has no effect, so it cannot overwrite a newer scope.
    /// </summary>
    private sealed class Scope : DisposableBase
    {
        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="Scope"/> class.
        /// </summary>
        /// <param name="logger">The logger that owns the scope chain.</param>
        /// <param name="parentScope">The scope to restore when this scope ends, or <see langword="null"/>.</param>
        public Scope(TraceLogger logger, ScopeNode? parentScope)
        {
            _logger = logger;
            _parentScope = parentScope;
        }
        #endregion

        #region Fields
        private readonly TraceLogger _logger;
        private readonly ScopeNode? _parentScope;
        private bool _restored;
        #endregion

        #region Methods
        /// <summary>
        /// Restores the parent scope on the first managed dispose.
        /// </summary>
        /// <param name="disposing"><see langword="true"/> when called from <c>Dispose()</c>; <see langword="false"/> when called from a finalizer.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && !_restored)
            {
                _restored = true;
                _logger._currentScope.Value = _parentScope;
            }

            base.Dispose(disposing);
        }
        #endregion
    }
    #endregion
}
