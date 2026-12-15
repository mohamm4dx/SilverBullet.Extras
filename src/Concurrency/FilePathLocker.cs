using System.Collections.Concurrent;

namespace SilverBullet.Extras;

/// <summary>
/// A static, thread-safe registry of <see cref="AsyncReadWriteLock"/> instances keyed by file name.
/// It uses reference counting so that a lock is disposed only after every caller that obtained it has released it.
/// </summary>
/// <remarks>
/// Every successful call to <see cref="GetHandle(string)"/> must be paired with exactly one call to
/// <see cref="ReleaseHandle(string)"/>, preferably in a finally block.
/// A caller must not use the returned lock after releasing its handle, because the lock may already be disposed.
/// Keys are compared with <see cref="StringComparer.OrdinalIgnoreCase"/> and are not normalized:
/// relative paths, absolute paths and paths containing '..' map to different locks, and case-only differences map to the same lock even on case-sensitive file systems.
/// </remarks>
public static class FilePathLocker
{
    #region Fields
    // Active locks, keyed by file name.
    private static readonly ConcurrentDictionary<string, RefCountedLock> Locks = new(StringComparer.OrdinalIgnoreCase);
    #endregion

    #region Methods
    /// <summary>
    /// Gets the read-write lock for the specified file name and increments its reference count.
    /// The lock is created when it does not exist.
    /// </summary>
    /// <param name="fileName">The name of the file to lock.</param>
    /// <returns>The <see cref="AsyncReadWriteLock"/> instance for the file.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="fileName"/> is null, empty or whitespace.</exception>
    public static AsyncReadWriteLock GetHandle(string fileName)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(fileName, "Filename cannot be null or empty.", nameof(fileName));

        while (true)
        {
            var refLock = Locks.GetOrAdd(fileName, _ => new RefCountedLock());

            lock (refLock)
            {
                // A negative count means another thread has already retired this instance; fetch a fresh one.
                if (refLock.RefCount < 0)
                {
                    continue;
                }

                refLock.RefCount++;
                return refLock.Lock;
            }
        }
    }

    /// <summary>
    /// Decrements the reference count for the lock associated with the specified file.
    /// When the count reaches zero, the lock is removed from the registry and disposed.
    /// Calls with a null, empty or unknown file name, or for an already retired lock, are ignored.
    /// </summary>
    /// <param name="fileName">The name of the file whose lock should be released.</param>
    public static void ReleaseHandle(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            return;
        }

        if (!Locks.TryGetValue(fileName, out var refLock))
        {
            return;
        }

        lock (refLock)
        {
            // Ignore unmatched releases so that the count never goes below zero.
            if (refLock.RefCount <= 0)
            {
                return;
            }

            refLock.RefCount--;

            if (refLock.RefCount == 0)
            {
                // Retire the instance so that concurrent GetHandle calls fetch a new one.
                refLock.RefCount = -1;

                // Remove only this exact instance, never a newer one stored under the same key.
                ((ICollection<KeyValuePair<string, RefCountedLock>>)Locks).Remove(new KeyValuePair<string, RefCountedLock>(fileName, refLock));

                refLock.Lock.Dispose();
            }
        }
    }
    #endregion

    #region Nested Types
    /// <summary>
    /// Holds a lock instance together with its reference count.
    /// </summary>
    private sealed class RefCountedLock
    {
        #region Properties
        /// <summary>
        /// The underlying read-write lock.
        /// </summary>
        public AsyncReadWriteLock Lock { get; } = new();

        /// <summary>
        /// The number of callers currently holding this lock.
        /// A value of -1 means the instance is retired and disposed. Always accessed under <c>lock(this)</c>.
        /// </summary>
        public int RefCount;
        #endregion
    }
    #endregion
}
