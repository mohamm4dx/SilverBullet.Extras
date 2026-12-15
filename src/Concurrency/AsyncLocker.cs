using System.Collections.Concurrent;

namespace SilverBullet.Extras;

/// <summary>
/// Provides a mechanism for managing named asynchronous and synchronous locks.
/// This class uses <see cref="SemaphoreSlim"/> so that async callers wait without blocking threads.
/// The locks are not reentrant: acquiring the same key again before releasing it waits forever.
/// </summary>
public sealed class AsyncLocker : DisposableBase
{
    #region Fields
    /// <summary>
    /// Holds the active semaphores associated with unique string keys, compared with <see cref="StringComparer.Ordinal"/>.
    /// </summary>
    private readonly ConcurrentDictionary<string, RefCountedSemaphore> _semaphores = new(StringComparer.Ordinal);
    #endregion

    #region Methods
    // --- Async ---
    /// <summary>
    /// Asynchronously acquires a lock for the specified unique key.
    /// Ensure that <see cref="Release(string)"/> is called once the operation is complete.
    /// </summary>
    /// <param name="key">The unique string key representing the lock.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <returns>A task that will complete when the lock has been acquired.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="key"/> is null, empty, or whitespace.</exception>
    /// <exception cref="OperationCanceledException">Thrown through the returned task when the wait is canceled; the lock is not held in that case.</exception>
    public Task AcquireAsync(string key, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(key, "Key cannot be null or empty.", nameof(key));
        var entry = GetOrAddEntry(key);
        return WaitForEntryAsync(key, entry, cancellationToken);
    }

    /// <summary>
    /// Asynchronously acquires a lock using a combination of a class type and a method name.
    /// Ensure that <see cref="Release(Type, string)"/> is called once the operation is complete.
    /// </summary>
    /// <param name="classType">The type of the class requesting the lock.</param>
    /// <param name="methodName">The name of the method requesting the lock.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <returns>A task that will complete when the lock has been acquired.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="classType"/> is null or <paramref name="methodName"/> is null or whitespace.</exception>
    /// <exception cref="OperationCanceledException">Thrown through the returned task when the wait is canceled; the lock is not held in that case.</exception>
    public Task AcquireAsync(Type classType, string methodName, CancellationToken cancellationToken = default)
    {
        return AcquireAsync(GetKey(classType, methodName), cancellationToken);
    }

    /// <summary>
    /// Wraps the execution of an asynchronous worker delegate inside an exclusive lock.
    /// The lock is automatically acquired before execution and released afterward.
    /// </summary>
    /// <param name="key">The unique string key representing the lock.</param>
    /// <param name="worker">The asynchronous delegate to execute within the lock.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <returns>A task representing the asynchronous execution of the lock and the worker delegate.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="key"/> is null, empty, or whitespace, or when <paramref name="worker"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled before the lock is acquired.</exception>
    public async Task LockAsync(string key, Func<Task> worker, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNull(worker, nameof(worker));
        await AcquireAsync(key, cancellationToken).ConfigureAwait(false);
        try
        {
            await worker().ConfigureAwait(false);
        }
        finally
        {
            Release(key);
        }
    }

    /// <summary>
    /// Wraps the execution of an asynchronous worker delegate returning a result inside an exclusive lock.
    /// The lock is automatically acquired before execution and released afterward.
    /// </summary>
    /// <typeparam name="T">The type of the result returned by the worker delegate.</typeparam>
    /// <param name="key">The unique string key representing the lock.</param>
    /// <param name="worker">The asynchronous delegate to execute within the lock, returning a value of type <typeparamref name="T"/>.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <returns>A task containing the result of the worker delegate execution.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="key"/> is null, empty, or whitespace, or when <paramref name="worker"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled before the lock is acquired.</exception>
    public async Task<T> LockAsync<T>(string key, Func<Task<T>> worker, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNull(worker, nameof(worker));
        await AcquireAsync(key, cancellationToken).ConfigureAwait(false);
        try
        {
            return await worker().ConfigureAwait(false);
        }
        finally
        {
            Release(key);
        }
    }

    /// <summary>
    /// Wraps the execution of an asynchronous worker delegate inside an exclusive lock derived from a class type and method name.
    /// The lock is automatically acquired before execution and released afterward.
    /// </summary>
    /// <param name="classType">The type of the class requesting the lock.</param>
    /// <param name="methodName">The name of the method requesting the lock.</param>
    /// <param name="worker">The asynchronous delegate to execute within the lock.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <returns>A task representing the asynchronous execution of the lock and the worker delegate.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="classType"/> is null, <paramref name="methodName"/> is null or whitespace, or <paramref name="worker"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled before the lock is acquired.</exception>
    public Task LockAsync(Type classType, string methodName, Func<Task> worker, CancellationToken cancellationToken = default)
    {
        return LockAsync(GetKey(classType, methodName), worker, cancellationToken);
    }

    // --- Sync ---
    /// <summary>
    /// Synchronously acquires a lock for the specified unique key.
    /// Ensure that <see cref="Release(string)"/> is called once the operation is complete.
    /// </summary>
    /// <param name="key">The unique string key representing the lock.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="key"/> is null, empty, or whitespace.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled; the lock is not held in that case.</exception>
    public void Acquire(string key, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(key, "Key cannot be null or empty.", nameof(key));
        var entry = GetOrAddEntry(key);
        var acquired = false;
        try
        {
            entry.Semaphore.Wait(cancellationToken);
            acquired = true;
        }
        finally
        {
            if (!acquired)
            {
                Leave(key, entry, false);
            }
        }
    }

    /// <summary>
    /// Synchronously acquires a lock using a combination of a class type and method name.
    /// Ensure that <see cref="Release(Type, string)"/> is called once the operation is complete.
    /// </summary>
    /// <param name="classType">The type of the class requesting the lock.</param>
    /// <param name="methodName">The name of the method requesting the lock.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="classType"/> is null or <paramref name="methodName"/> is null or whitespace.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled; the lock is not held in that case.</exception>
    public void Acquire(Type classType, string methodName, CancellationToken cancellationToken = default)
    {
        Acquire(GetKey(classType, methodName), cancellationToken);
    }

    /// <summary>
    /// Wraps the execution of a synchronous worker delegate inside an exclusive lock.
    /// The lock is automatically acquired before execution and released afterward.
    /// </summary>
    /// <param name="key">The unique string key representing the lock.</param>
    /// <param name="worker">The synchronous action to execute within the lock.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="key"/> is null, empty, or whitespace, or when <paramref name="worker"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled before the lock is acquired.</exception>
    public void Lock(string key, Action worker, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNull(worker, nameof(worker));
        Acquire(key, cancellationToken);
        try
        {
            worker();
        }
        finally
        {
            Release(key);
        }
    }

    /// <summary>
    /// Wraps the execution of a synchronous worker delegate returning a result inside an exclusive lock.
    /// The lock is automatically acquired before execution and released afterward.
    /// </summary>
    /// <typeparam name="T">The type of the result returned by the worker delegate.</typeparam>
    /// <param name="key">The unique string key representing the lock.</param>
    /// <param name="worker">The synchronous function to execute within the lock, returning a value of type <typeparamref name="T"/>.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <returns>The result produced by the executed worker delegate.</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="key"/> is null, empty, or whitespace, or when <paramref name="worker"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled before the lock is acquired.</exception>
    public T Lock<T>(string key, Func<T> worker, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNull(worker, nameof(worker));
        Acquire(key, cancellationToken);
        try
        {
            return worker();
        }
        finally
        {
            Release(key);
        }
    }

    /// <summary>
    /// Wraps the execution of a synchronous worker delegate inside an exclusive lock derived from a class type and method name.
    /// The lock is automatically acquired before execution and released afterward.
    /// </summary>
    /// <param name="classType">The type of the class requesting the lock.</param>
    /// <param name="methodName">The name of the method requesting the lock.</param>
    /// <param name="worker">The synchronous action to execute within the lock.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="classType"/> is null, <paramref name="methodName"/> is null or whitespace, or <paramref name="worker"/> is null.</exception>
    /// <exception cref="OperationCanceledException">Thrown when the wait is canceled before the lock is acquired.</exception>
    public void Lock(Type classType, string methodName, Action worker, CancellationToken cancellationToken = default)
    {
        Lock(GetKey(classType, methodName), worker, cancellationToken);
    }

    // --- Release ---
    /// <summary>
    /// Releases the lock associated with the specified key.
    /// Decrements the reference count and disposes the semaphore when no other caller holds or awaits it.
    /// Call it only after a successful acquire of the same key; otherwise another caller's lock may be released.
    /// </summary>
    /// <param name="key">The unique string key representing the lock.</param>
    public void Release(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return;

        if (_semaphores.TryGetValue(key, out var entry))
        {
            Leave(key, entry, true);
        }
    }

    /// <summary>
    /// Releases the lock associated with the specified class type and method name.
    /// </summary>
    /// <param name="classType">The type of the class that requested the lock.</param>
    /// <param name="methodName">The name of the method that requested the lock.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="classType"/> is null or <paramref name="methodName"/> is null or whitespace.</exception>
    public void Release(Type classType, string methodName)
    {
        Release(GetKey(classType, methodName));
    }

    // --- Helpers ---
    /// <summary>
    /// Waits on the entry's semaphore and gives the reference back if the wait does not complete.
    /// </summary>
    /// <param name="key">The unique string key representing the lock.</param>
    /// <param name="entry">The reference-counted semaphore already registered for the key.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the wait operation.</param>
    /// <returns>A task that completes when the semaphore has been acquired.</returns>
    private async Task WaitForEntryAsync(string key, RefCountedSemaphore entry, CancellationToken cancellationToken)
    {
        var acquired = false;
        try
        {
            await entry.Semaphore.WaitAsync(cancellationToken).ConfigureAwait(false);
            acquired = true;
        }
        finally
        {
            if (!acquired)
            {
                Leave(key, entry, false);
            }
        }
    }

    /// <summary>
    /// Retrieves the reference-counted semaphore for the given key, or creates one, and increments its reference count.
    /// </summary>
    /// <param name="key">The unique string key representing the lock.</param>
    /// <returns>The entry whose reference count has been incremented.</returns>
    private RefCountedSemaphore GetOrAddEntry(string key)
    {
        while (true)
        {
            var entry = _semaphores.GetOrAdd(key, _ => new RefCountedSemaphore());

            lock (entry)
            {
                // If the entry is being disposed by another thread, loop and try again
                if (entry.RefCount < 0) continue;

                entry.RefCount++;
                return entry;
            }
        }
    }

    /// <summary>
    /// Gives back one reference to the entry and removes and disposes it when no references remain.
    /// </summary>
    /// <param name="key">The unique string key representing the lock.</param>
    /// <param name="entry">The entry to leave.</param>
    /// <param name="releaseSemaphore"><c>true</c> to release the underlying semaphore (the caller held the lock); <c>false</c> when the caller never acquired it.</param>
    private void Leave(string key, RefCountedSemaphore entry, bool releaseSemaphore)
    {
        lock (entry)
        {
            // If already disposed, ignore
            if (entry.RefCount < 0) return;

            if (releaseSemaphore)
            {
                // Release the underlying semaphore to unblock waiting threads
                entry.Semaphore.Release();
            }

            entry.RefCount--;

            if (entry.RefCount == 0)
            {
                entry.RefCount = -1; // Mark as dead
                _semaphores.TryRemove(key, out _);
                entry.Semaphore.Dispose();
            }
        }
    }

    /// <summary>
    /// Combines a class type and a method name into a single string key.
    /// </summary>
    /// <param name="classType">The type of the class.</param>
    /// <param name="methodName">The name of the method.</param>
    /// <returns>A concatenated string representing the unique key (e.g., "Namespace.ClassName.MethodName").</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="classType"/> is null or <paramref name="methodName"/> is null or whitespace.</exception>
    private static string GetKey(Type classType, string methodName)
    {
        ThrowHelper.ThrowIfNull(classType, nameof(classType));
        ThrowHelper.ThrowIfNullOrWhiteSpace(methodName, "Method name cannot be null or empty.", nameof(methodName));

        return string.Concat(classType.FullName, ".", methodName);
    }

    /// <summary>
    /// Releases all resources used by the <see cref="AsyncLocker"/> instance and disposes every active semaphore.
    /// Callers still waiting on a semaphore are not woken.
    /// </summary>
    /// <param name="disposing">True to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            foreach (var entry in _semaphores.Values)
            {
                lock (entry)
                {
                    if (entry.RefCount >= 0)
                    {
                        entry.RefCount = -1;
                        entry.Semaphore.Dispose();
                    }
                }
            }

            _semaphores.Clear();
        }

        base.Dispose(disposing);
    }
    #endregion

    #region Nested Types
    /// <summary>
    /// A wrapper class that holds the semaphore and tracks how many threads are using or waiting for it.
    /// </summary>
    private sealed class RefCountedSemaphore
    {
        /// <summary>
        /// Gets the underlying semaphore, configured to act as an exclusive lock allowing only one concurrent thread.
        /// </summary>
        public SemaphoreSlim Semaphore { get; } = new(1, 1);

        /// <summary>
        /// The number of callers currently holding or awaiting this semaphore.
        /// A value of -1 indicates that the object is disposed and no longer usable.
        /// </summary>
        public int RefCount = 0;
    }
    #endregion
}
