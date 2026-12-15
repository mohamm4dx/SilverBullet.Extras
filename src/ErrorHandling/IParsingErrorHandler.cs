namespace SilverBullet.Extras;

/// <summary>
/// Implementations are passed to computations that can throw parsing errors,
/// so that an error is handled without stopping the computation.
/// </summary>
public interface IParsingErrorHandler
{
    #region Methods
    /// <summary>
    /// Handles a parsing error.
    /// </summary>
    /// <param name="error">The parsing error to handle.</param>
    void HandleError(ErrorInfo error);

    /// <summary>
    /// Optionally notifies the user about a parsing error.
    /// Implementations that show messages to the user should use <c>IUserNotifier</c>.
    /// </summary>
    /// <param name="error">The parsing error to report.</param>
    void NotifyUser(ErrorInfo error);

    /// <summary>
    /// Sets the callback that is invoked when a parsing error occurs.
    /// </summary>
    /// <param name="callback">The callback to invoke when an error occurs.</param>
    void SetErrorCallback(Action<ErrorInfo>? callback);
    #endregion
}
