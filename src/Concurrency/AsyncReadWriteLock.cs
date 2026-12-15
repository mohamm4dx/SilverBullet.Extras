namespace SilverBullet.Extras;

/// <summary>
/// Synchronizes access to a resource: multiple readers may hold the lock together, while a writer holds it exclusively.
/// The lock is not reentrant and does not support upgrading a read lock to a write lock.
/// Acquiring a write lock from a thread that already holds a read or write lock deadlocks.
/// Readers can keep the lock indefinitely while writers wait, so writers may starve under constant read traffic.
/// </summary>
public sealed class AsyncReadWriteLock : DisposableBase
{
    #region Fields
    // Acts as the exclusive lock for writers. Also acquired by the first reader to block writers.
    private readonly SemaphoreSlim _writeLock = new(1, 1);

    // Protects _readersCount so that increments and decrements are thread-safe.
    private readonly SemaphoreSlim _readerTracker = new(1, 1);

    // The number of readers currently holding the read lock.
    private int _readersCount = 0;
    #endregion

    #region Methods
    /// <summary>
    /// Acquires a read lock synchronously. Multiple threads can hold the read lock at the same time.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation requests.</param>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled; the lock is not held in that case.</exception>
    public void EnterReadLock(CancellationToken cancellationToken = default)
    {
        _readerTracker.Wait(cancellationToken);
        try
        {
            if (_readersCount == 0)
            {
                // The first reader acquires the write lock to block incoming writers.
                _writeLock.Wait(cancellationToken);
            }
            _readersCount++;
        }
        finally
        {
            _readerTracker.Release();
        }
    }

    /// <summary>
    /// Acquires a read lock asynchronously. Multiple threads can hold the read lock at the same time.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation requests.</param>
    /// <returns>A task that completes when the read lock has been acquired.</returns>
    /// <exception cref="OperationCanceledException">Thrown through the returned task when the wait is canceled; the lock is not held in that case.</exception>
    public async Task EnterReadLockAsync(CancellationToken cancellationToken = default)
    {
        await _readerTracker.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_readersCount == 0)
            {
                // The first reader acquires the write lock to block incoming writers.
                await _writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
            }
            _readersCount++;
        }
        finally
        {
            _readerTracker.Release();
        }
    }

    /// <summary>
    /// Acquires the exclusive write lock synchronously. Only one thread can hold it at a time.
    /// Blocks while any reader holds the read lock.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation requests.</param>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled; the lock is not held in that case.</exception>
    public void EnterWriteLock(CancellationToken cancellationToken = default)
    {
        _writeLock.Wait(cancellationToken);
    }

    /// <summary>
    /// Acquires the exclusive write lock asynchronously. Only one thread can hold it at a time.
    /// Waits while any reader holds the read lock.
    /// </summary>
    /// <param name="cancellationToken">Token to observe for cancellation requests.</param>
    /// <returns>A task that completes when the write lock has been acquired.</returns>
    /// <exception cref="OperationCanceledException">Thrown through the returned task when the wait is canceled; the lock is not held in that case.</exception>
    public async Task EnterWriteLockAsync(CancellationToken cancellationToken = default)
    {
        await _writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Releases one read lock. The last reader to exit releases the write lock so that waiting writers can proceed.
    /// Must be called exactly once for each successful <see cref="EnterReadLock"/> or <see cref="EnterReadLockAsync"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when no read lock is currently held.</exception>
    public void ExitReadLock()
    {
        // This wait is not cancelable. It only protects a counter update, but it can still block while another
        // reader is waiting for the write lock inside EnterReadLockAsync.
        _readerTracker.Wait();
        try
        {
            if (_readersCount == 0)
            {
                throw new InvalidOperationException("ExitReadLock was called without a matching EnterReadLock.");
            }

            _readersCount--;
            if (_readersCount == 0)
            {
                _writeLock.Release();
            }
        }
        finally
        {
            _readerTracker.Release();
        }
    }

    /// <summary>
    /// Releases the exclusive write lock.
    /// Must be called exactly once for each successful <see cref="EnterWriteLock"/> or <see cref="EnterWriteLockAsync"/>.
    /// </summary>
    /// <exception cref="SemaphoreFullException">Thrown when the write lock is not currently held.</exception>
    public void ExitWriteLock()
    {
        _writeLock.Release();
    }

    /// <summary>
    /// Releases all resources used by the current instance of the <see cref="AsyncReadWriteLock"/> class.
    /// Threads still waiting for a lock are not woken, and using the lock after disposal is not supported.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _writeLock.Dispose();
            _readerTracker.Dispose();
        }
        base.Dispose(disposing);
    }
    #endregion
}
