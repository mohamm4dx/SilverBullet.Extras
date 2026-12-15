using System.Collections.Specialized;

namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for collections.
/// </summary>
public static class CollectionExtensions
{
    #region Methods
    /// <summary>
    /// Modifies a collection in-place by removing items from the collection that match
    /// a given <see cref="Predicate{T}"/>.
    /// </summary>
    /// <remarks>
    /// This method's performance depends on the type of collection being modified.
    /// For collections such as sets, the existing implementation will be used.
    /// For collections implementing <see cref="IList{T}"/>, the method will perform better
    /// because the collection can be enumerated more efficiently.
    /// For all other collections, the items to remove will be buffered and <see cref="ICollection{T}.Remove"/>,
    /// will be called individually which, depending on the collection type, can be very slow,
    /// resulting in an O(n) scan to determine the items to remove, then a separate O(n) scan for each item that matched.
    /// </remarks>
    /// <typeparam name="T">The type of item in the collection.</typeparam>
    /// <param name="collection">The collection to remove from.</param>
    /// <param name="match">The predicate that determines if the item will be removed.</param>
    /// <returns>The number of items removed.</returns>
    /// <example>
    /// The following example demonstrates how to use the <see cref="RemoveWhere{T}"/> method
    /// to remove even numbers from a collection of integers.
    /// <code>
    /// var numbers = new Collection&lt;int&gt;() { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
    /// numbers.RemoveWhere(x => x % 2 == 0);  // remove even numbers
    /// </code>
    /// </example>
    public static int RemoveWhere<T>(this ICollection<T> collection, Predicate<T> match)
    {
        // Check for null arguments.
        ThrowHelper.ThrowIfNull(collection);
        ThrowHelper.ThrowIfNull(match);
        // Check if the collection is read-only.
        ThrowHelper.ThrowIfNotSupported(collection.IsReadOnly, "The collection is read-only.");
        // If the collection is a HashSet or SortedSet, defer to their implementation.
        var hashSetOfT = collection as HashSet<T>;
        if (hashSetOfT != null)
        {
            return hashSetOfT.RemoveWhere(match);
        }
        var sortedSetOfT = collection as SortedSet<T>;
        if (sortedSetOfT != null)
        {
            return sortedSetOfT.RemoveWhere(match);
        }
        // If the collection is a List, use the RemoveAll method.
        var listOfT = collection as List<T>;
        if (listOfT != null)
        {
            return listOfT.RemoveAll(match);
        }
        // For other collections, use a temporary list to store items to remove.
        int removed = 0;
        // If the collection is an IList, remove items in reverse order to avoid index shifting.
        var list = collection as IList<T>;
        if (list != null)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                T item = list[i];
                if (match(item))
                {
                    list.RemoveAt(i);
                    removed++;
                }
            }
            return removed;
        }
        // For other collections, buffer items to remove in a temporary list.
        var itemsToRemove = new List<T>(from x in collection where match(x) select x);
        foreach (T item in itemsToRemove)
        {
            if (collection.Remove(item))
            {
                removed++;
            }
        }
        return removed;
    }

    /// <summary>
    /// Removes all elements that match the specified asynchronous predicate from the collection.
    /// Supports various collection types for optimal performance.
    /// </summary>
    /// <typeparam name="T">The type of elements in the collection.</typeparam>
    /// <param name="collection">The collection to modify.</param>
    /// <param name="match">The asynchronous predicate that determines whether an element should be removed.</param>
    /// <returns>The number of elements removed.</returns>
    public static async Task<int> RemoveWhereAsync<T>(this ICollection<T> collection, Func<T, Task<bool>> match)
    {
        // Check for null arguments.
        ThrowHelper.ThrowIfNull(collection);
        ThrowHelper.ThrowIfNull(match);
        // Check if the collection is read-only.
        ThrowHelper.ThrowIfNotSupported(collection.IsReadOnly, "The collection is read-only.");

        int removedCount = 0;

        // Handle HashSet<T>
        if (collection is HashSet<T> hashSet)
        {
            var itemsToRemove = new List<T>();
            foreach (var item in collection)
            {
                if (await match(item).ConfigureAwait(false))
                {
                    itemsToRemove.Add(item);
                }
            }
            foreach (var item in itemsToRemove)
            {
                if (hashSet.Remove(item))
                {
                    removedCount++;
                }
            }
            return removedCount;
        }

        // Handle SortedSet<T>
        if (collection is SortedSet<T> sortedSet)
        {
            var itemsToRemove = new List<T>();
            foreach (var item in collection)
            {
                if (await match(item).ConfigureAwait(false))
                {
                    itemsToRemove.Add(item);
                }
            }
            foreach (var item in itemsToRemove)
            {
                if (sortedSet.Remove(item))
                {
                    removedCount++;
                }
            }
            return removedCount;
        }

        // Handle List<T>
        if (collection is List<T> list)
        {
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var item = list[i];
                if (await match(item).ConfigureAwait(false))
                {
                    list.RemoveAt(i);
                    removedCount++;
                }
            }
            return removedCount;
        }

        // Handle IList<T>
        if (collection is IList<T> iList)
        {
            for (int i = iList.Count - 1; i >= 0; i--)
            {
                var item = iList[i];
                if (await match(item).ConfigureAwait(false))
                {
                    iList.RemoveAt(i);
                    removedCount++;
                }
            }
            return removedCount;
        }

        // For other ICollection<T>
        var itemsToRemoveBuffer = new List<T>();
        foreach (var item in collection)
        {
            if (await match(item).ConfigureAwait(false))
            {
                itemsToRemoveBuffer.Add(item);
            }
        }
        foreach (var item in itemsToRemoveBuffer)
        {
            if (collection.Remove(item))
            {
                removedCount++;
            }
        }

        return removedCount;
    }

    /// <summary>
    /// Determines whether the specified key exists in the <see cref="NameValueCollection"/>.
    /// This extension method checks if a value associated with the specified key is present
    /// or iterates through the collection's keys to verify the presence of the key in a case-insensitive manner.
    /// </summary>
    /// <param name="collection">The <see cref="NameValueCollection"/> instance being extended.</param>
    /// <param name="key">The key to check for existence in the collection.</param>
    /// <returns><see langword="true"/> if the specified key exists; otherwise, <see langword="false"/>.
    /// </returns>
    public static bool ContainsKey(this NameValueCollection collection, string key)
    {
        // Check if the key has an associated value.
        return collection.Get(key) != null
            // I'm using Keys instead of AllKeys because AllKeys, being a mutable array,
            // can get out-of-sync if mutated (it weirdly re-syncs when you modify the collection).
            // I'm also not 100% sure that OrdinalIgnoreCase is the right comparer to use here.
            // The MSDN docs only say that the "default" case-insensitive comparer is used
            // but it could be current culture or invariant culture
            || collection.Keys.Cast<string>().Contains(key, StringComparison.OrdinalIgnoreCase); // Check for the key case-insensitively
    }
    #endregion
}
