namespace SilverBullet.Extras;

/// <summary>
/// A simple thread-safe queue whose dequeue operations wait until an item is available.
/// Supports both synchronous and asynchronous access.
/// </summary>
/// <typeparam name="T">The type of elements stored in the queue.</typeparam>
public sealed class LazyQueue<T> : DisposableBase
{
    #region Fields
    private readonly Queue<T> _queue = new();

    // Guards access to the queue.
    private readonly SemaphoreSlim _mutation = new(1, 1);

    // Counts the items available for dequeue.
    private readonly SemaphoreSlim _availability = new(0);
    #endregion

    #region Properties
    /// <summary>
    /// Gets the number of elements currently in the queue.
    /// This call blocks while another operation holds the internal lock.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown when the queue has been disposed.</exception>
    public int Count
    {
        get
        {
            _mutation.Wait();
            try
            {
                return _queue.Count;
            }
            finally
            {
                _mutation.Release();
            }
        }
    }
    #endregion

    #region Methods
    /// <summary>
    /// Enqueues a value asynchronously.
    /// </summary>
    /// <param name="value">The value to enqueue.</param>
    /// <param name="cancellationToken">A token to observe for cancellation requests.</param>
    /// <returns>A task that represents the enqueue operation.</returns>
    /// <exception cref="OperationCanceledException">Thrown when canceled before the value is enqueued.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the queue has been disposed.</exception>
    public async Task EnqueueAsync(T value, CancellationToken cancellationToken = default)
    {
        await _mutation.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _queue.Enqueue(value);
        }
        finally
        {
            _mutation.Release();
        }

        // Signal availability after releasing the mutation lock.
        _availability.Release();
    }

    /// <summary>
    /// Enqueues a value synchronously. Blocks the calling thread until the value is enqueued.
    /// </summary>
    /// <param name="value">The value to enqueue.</param>
    /// <exception cref="ObjectDisposedException">Thrown when the queue has been disposed.</exception>
    public void Enqueue(T value)
    {
        _mutation.Wait();
        try
        {
            _queue.Enqueue(value);
        }
        finally
        {
            _mutation.Release();
        }

        _availability.Release();
    }

    /// <summary>
    /// Dequeues a value asynchronously. Waits without blocking a thread if the queue is empty.
    /// </summary>
    /// <param name="cancellationToken">A token to observe for cancellation requests while waiting for an item.</param>
    /// <returns>A task that yields the dequeued value.</returns>
    /// <exception cref="OperationCanceledException">Thrown when canceled while waiting; no item is removed in that case.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the queue has been disposed.</exception>
    public async Task<T> DequeueAsync(CancellationToken cancellationToken = default)
    {
        await _availability.WaitAsync(cancellationToken).ConfigureAwait(false);

        // The item is already reserved for this caller, so the lock is taken without a token.
        // Otherwise a cancellation here would consume the count and leave the item stranded.
        await _mutation.WaitAsync().ConfigureAwait(false);
        try
        {
            return _queue.Dequeue();
        }
        finally
        {
            _mutation.Release();
        }
    }

    /// <summary>
    /// Dequeues a value synchronously. Blocks the calling thread if the queue is empty.
    /// </summary>
    /// <returns>The dequeued value.</returns>
    /// <exception cref="ObjectDisposedException">Thrown when the queue has been disposed.</exception>
    public T Dequeue()
    {
        _availability.Wait();

        _mutation.Wait();
        try
        {
            return _queue.Dequeue();
        }
        finally
        {
            _mutation.Release();
        }
    }

    /// <summary>
    /// Releases the semaphores used by the queue.
    /// Callers still waiting are not woken.
    /// </summary>
    /// <param name="disposing"><c>true</c> to release managed resources; <c>false</c> to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _availability.Dispose();
            _mutation.Dispose();
        }
        base.Dispose(disposing);
    }
    #endregion
}
