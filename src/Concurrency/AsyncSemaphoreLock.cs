namespace SilverBullet.Extras;

/// <summary>
/// An asynchronous exclusive lock that wraps <see cref="SemaphoreSlim"/> and supports the 'using' syntax.
/// Each successful acquisition returns its own handle, so a handle can be disposed only once and cannot release another caller's lock.
/// The lock is not reentrant: acquiring it again from the same flow before releasing it waits forever.
/// </summary>
/// <example>
/// <code>
/// using (await myLock.LockAsync())
/// {
///     // Your synchronized async code here
/// }
/// </code>
/// </example>
public class AsyncSemaphoreLock : DisposableBase
{
    #region Fields
    // Semaphore with initial count 1 for exclusive access.
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    #endregion

    #region Methods
    /// <summary>
    /// Acquires the lock asynchronously.
    /// Use with a 'using' statement so that the lock is released automatically.
    /// </summary>
    /// <param name="cancellationToken">An optional token to cancel the wait operation.</param>
    /// <returns>A task that yields an <see cref="IDisposable"/> which releases the lock when disposed.</returns>
    /// <exception cref="OperationCanceledException">Thrown through the returned task when the wait is canceled; the lock is not held in that case.</exception>
    public Task<IDisposable> LockAsync(CancellationToken cancellationToken = default)
    {
        var waitTask = _semaphore.WaitAsync(cancellationToken);

        // Fast path: the lock was acquired synchronously.
        if (waitTask.IsCompletedSuccessfully)
        {
            return Task.FromResult<IDisposable>(new ReleaseHandle(_semaphore));
        }

        // Slow path: wait without blocking a thread.
        return WaitAndCreateHandleAsync(waitTask);
    }

    /// <summary>
    /// Asynchronously acquires the lock, executes the provided worker, and releases the lock afterward.
    /// </summary>
    /// <param name="worker">The asynchronous delegate to execute within the lock.</param>
    /// <param name="cancellationToken">An optional token to cancel the lock acquisition.</param>
    /// <returns>A task representing the execution of the worker.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="worker"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled before the lock is acquired.</exception>
    public async Task LockAsync(Func<Task> worker, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNull(worker, nameof(worker));
        await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await worker().ConfigureAwait(false);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    /// <summary>
    /// Asynchronously acquires the lock, executes the provided worker, returns its result, and releases the lock afterward.
    /// </summary>
    /// <typeparam name="T">The type of the result returned by the worker.</typeparam>
    /// <param name="worker">The asynchronous delegate returning a result, executed within the lock.</param>
    /// <param name="cancellationToken">An optional token to cancel the lock acquisition.</param>
    /// <returns>A task containing the result of the worker.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="worker"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled before the lock is acquired.</exception>
    public async Task<T> LockAsync<T>(Func<Task<T>> worker, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNull(worker, nameof(worker));
        await _semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            return await worker().ConfigureAwait(false);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    /// <summary>
    /// Acquires the lock synchronously.
    /// Use with a 'using' statement so that the lock is released automatically.
    /// </summary>
    /// <param name="cancellationToken">An optional token to cancel the wait operation.</param>
    /// <returns>An <see cref="IDisposable"/> that releases the lock when disposed.</returns>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled; the lock is not held in that case.</exception>
    public IDisposable Lock(CancellationToken cancellationToken = default)
    {
        _semaphore.Wait(cancellationToken);
        return new ReleaseHandle(_semaphore);
    }

    /// <summary>
    /// Waits for the semaphore and then creates the release handle.
    /// </summary>
    /// <param name="waitTask">The task returned by <see cref="SemaphoreSlim.WaitAsync(CancellationToken)"/>.</param>
    /// <returns>A task that yields the release handle once the lock is acquired.</returns>
    private async Task<IDisposable> WaitAndCreateHandleAsync(Task waitTask)
    {
        await waitTask.ConfigureAwait(false);
        return new ReleaseHandle(_semaphore);
    }

    /// <summary>
    /// Releases the semaphore used by this instance.
    /// Threads still waiting for the lock are not woken.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release managed resources; <c>false</c> to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _semaphore.Dispose();
        }
        base.Dispose(disposing);
    }
    #endregion

    #region Nested Types
    /// <summary>
    /// Releases the semaphore once, no matter how many times <see cref="Dispose"/> is called.
    /// </summary>
    private sealed class ReleaseHandle : IDisposable
    {
        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="ReleaseHandle"/> class.
        /// </summary>
        /// <param name="semaphore">The semaphore that this handle releases.</param>
        public ReleaseHandle(SemaphoreSlim semaphore)
        {
            _semaphore = semaphore;
        }
        #endregion

        #region Fields
        private readonly SemaphoreSlim _semaphore;
        private int _released;
        #endregion

        #region Methods
        /// <summary>
        /// Releases the semaphore if this handle has not released it yet.
        /// </summary>
        public void Dispose()
        {
            if (Interlocked.Exchange(ref _released, 1) == 0)
            {
                _semaphore.Release();
            }
        }
        #endregion
    }
    #endregion
}
