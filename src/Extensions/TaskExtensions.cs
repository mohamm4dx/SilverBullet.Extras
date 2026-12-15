namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for <see cref="Task"/> and <see cref="Task{T}"/> to enhance their functionality.
/// </summary>
public static class TaskExtensions
{
    #region Methods
    /// <summary>
    /// Awaits the specified task while allowing a cancellation action to be executed if the provided <see cref="CancellationToken"/> is triggered.
    /// If the task fails while cancellation has been requested, an <see cref="OperationCanceledException"/> is thrown with the original exception as its inner exception.
    /// Otherwise, the original exception is rethrown unchanged.
    /// </summary>
    /// <typeparam name="T">The type of the task's result.</typeparam>
    /// <param name="task">The task to be awaited.</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/> to observe for cancellation requests.</param>
    /// <param name="action">The action to execute if cancellation is requested.</param>
    /// <param name="useSynchronizationContext">
    /// Indicates whether to execute the cancellation callback on the current synchronization context (true by default) or on a thread pool thread (false).
    /// </param>
    /// <returns>The result of the completed task.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="task"/> or <paramref name="action"/> is null.</exception>
    /// <exception cref="OperationCanceledException">
    /// Thrown if the task fails after cancellation was requested. The original exception is available as the inner exception.
    /// </exception>
    /// <remarks>
    /// This method registers the specified <paramref name="action"/> to be called if the <paramref name="cancellationToken"/> is canceled.
    /// The registration is disposed when the method completes.
    /// </remarks>
    public static async Task<T> WithCancellation<T>(this Task<T> task, CancellationToken cancellationToken,
        Action action, bool useSynchronizationContext = true)
    {
        ThrowHelper.ThrowIfNull(task, nameof(task));
        ThrowHelper.ThrowIfNull(action, nameof(action));

        using (cancellationToken.Register(action, useSynchronizationContext))
        {
            try
            {
                return await task;
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    // Wraps the failure; the original exception is kept as InnerException.
                    // NOTE: ThrowOperationCanceled does not accept a CancellationToken, so
                    // the thrown exception's CancellationToken property is not set (see notes).
                    ThrowHelper.ThrowOperationCanceled(ex.Message, ex);
                }

                throw;
            }
        }
    }
    #endregion
}
