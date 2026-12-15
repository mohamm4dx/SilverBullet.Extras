using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Represents detailed error information for any operation, including message, timestamp, error code, and exception.
/// This struct is used to encapsulate error details in a lightweight, value-type container for consistent error reporting.
/// </summary>
public struct ErrorInfo : IEquatable<ErrorInfo>
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="ErrorInfo"/> struct from an exception.
    /// The current UTC time is recorded as the occurrence time.
    /// </summary>
    /// <param name="exception">The exception that caused the error.</param>
    /// <param name="errorCode">An optional error code associated with the error.</param>
    public ErrorInfo(Exception exception, int? errorCode = null)
        : this(exception, null, null, errorCode)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ErrorInfo"/> struct with a description and the failed input.
    /// The current UTC time is recorded as the occurrence time.
    /// </summary>
    /// <param name="exception">The exception that caused the error.</param>
    /// <param name="description">A more specific error description.</param>
    /// <param name="failedToBeParsed">An optional string representing the input that failed to parse.</param>
    /// <param name="errorCode">An optional error code associated with the error.</param>
    public ErrorInfo(Exception exception, string? description, string? failedToBeParsed = null, int? errorCode = null)
    {
        OccurredAt = DateTime.UtcNow;
        Exception = exception;
        Description = description;
        FailedToBeParsed = failedToBeParsed;
        ErrorCode = errorCode;
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets a value indicating whether this instance holds error data. A default instance is not faulty.
    /// </summary>
    public bool IsFaulty => this != default;

    /// <summary>
    /// Gets the error message from the underlying exception, or null when there is no exception.
    /// </summary>
    public string? Message => Exception?.Message;

    /// <summary>
    /// Gets or sets the date and time when the error occurred (UTC).
    /// </summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>
    /// Gets or sets the error code, if applicable. May be null.
    /// </summary>
    public int? ErrorCode { get; set; }

    /// <summary>
    /// Gets the exception that caused the error. May be null.
    /// </summary>
    public Exception? Exception { get; }

    /// <summary>
    /// Gets the original string that failed to parse, if applicable. May be null.
    /// </summary>
    public string? FailedToBeParsed { get; }

    /// <summary>
    /// Gets or sets a more specific description of the error. May be null.
    /// </summary>
    public string? Description { get; set; }
    #endregion

    #region Methods
    // --- Equality ---
    /// <inheritdoc/>
    public bool Equals(ErrorInfo other) =>
        Exception == other.Exception &&
        OccurredAt == other.OccurredAt &&
        ErrorCode == other.ErrorCode &&
        Description == other.Description;

    // --- Overrides ---
    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is ErrorInfo other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Exception, OccurredAt, Description, ErrorCode);

    /// <summary>
    /// Returns a <see cref="string"/> representation of the <see cref="ErrorInfo"/> object.
    /// </summary>
    /// <returns>A <see cref="string"/> describing the error.</returns>
    public override string ToString()
    {
        var builder = new StringBuilder();
        builder.AppendLine($"Message: {Message}");
        builder.AppendLine($"Occurred At: {OccurredAt}");

        if (ErrorCode.HasValue)
            builder.AppendLine($"Error Code: {ErrorCode.Value}");

        if (Exception != null)
        {
            builder.AppendLine($"Exception: {Exception.Message}");
            if (!string.IsNullOrWhiteSpace(Exception.StackTrace))
                builder.AppendLine($"Stack Trace: {Exception.StackTrace}");
        }

        if (!string.IsNullOrWhiteSpace(FailedToBeParsed))
            builder.AppendLine($"Failed To Parse: {FailedToBeParsed}");

        if (!string.IsNullOrWhiteSpace(Description))
            builder.AppendLine($"Description: {Description}");

        return builder.ToString();
    }

    // --- Operators ---
    /// <summary>
    /// Determines whether two <see cref="ErrorInfo"/> instances are equal.
    /// </summary>
    /// <param name="left">The first instance.</param>
    /// <param name="right">The second instance.</param>
    /// <returns>True if the instances are equal; otherwise, false.</returns>
    public static bool operator ==(ErrorInfo left, ErrorInfo right) => left.Equals(right);

    /// <summary>
    /// Determines whether two <see cref="ErrorInfo"/> instances are not equal.
    /// </summary>
    /// <param name="left">The first instance.</param>
    /// <param name="right">The second instance.</param>
    /// <returns>True if the instances are not equal; otherwise, false.</returns>
    public static bool operator !=(ErrorInfo left, ErrorInfo right) => !left.Equals(right);
    #endregion
}
