namespace SilverBullet.Extras;

/// <inheritdoc />
/// <summary>
/// Exception indicating that one or more substrings could not be found between two substrings.
/// </summary>
public sealed class SubstringException : Exception
{
    #region Constructor
    /// <inheritdoc />
    /// <summary>
    /// Initializes a new instance of the <see cref="SubstringException"/> class.
    /// </summary>
    public SubstringException()
    {
    }

    /// <inheritdoc />
    /// <inheritdoc cref="SubstringException()"/>
    public SubstringException(string message) : base(message)
    {
    }

    /// <inheritdoc />
    /// <inheritdoc cref="SubstringException()"/>
    public SubstringException(string message, Exception innerException) : base(message, innerException)
    {
    }
    #endregion
}
