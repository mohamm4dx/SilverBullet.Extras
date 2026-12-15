using System.Collections.Concurrent;

namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for the <see cref="IEnumerable{T}"/> interface, allowing for easier manipulation and export of collections.
/// </summary>
public static class EnumerableExtensions
{
    #region Methods
    /// <summary>
    /// Saves the specified collection to a file, using the provided mapping function to convert each item to a string.
    /// </summary>
    /// <typeparam name="T">The type of items in the collection.</typeparam>
    /// <param name="items">The collection to save to a file.</param>
    /// <param name="fileName">The name of the file to save to.</param>
    /// <param name="mapping">The function to use to convert each item to a string.</param>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or <paramref name="mapping"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="fileName"/> is null, empty, or whitespace.</exception>
    public static void SaveToFile<T>(this IEnumerable<T> items, string fileName, Func<T, string> mapping)
    {
        ThrowHelper.ThrowIfNull(items, nameof(items));
        ThrowHelper.ThrowIfNull(mapping, nameof(mapping));
        ThrowHelper.ThrowIfNullOrWhiteSpace(fileName, paramName: nameof(fileName));

        File.WriteAllLines(fileName, items.Select(mapping));
    }

    /// <summary>
    /// Converts the specified collection to a string, using the provided mapping function to convert each item to a string and separating the items with the specified separator.
    /// </summary>
    /// <typeparam name="T">The type of items in the collection.</typeparam>
    /// <param name="items">The collection to convert to a string.</param>
    /// <param name="mapping">The function to use to convert each item to a string.</param>
    /// <param name="separator">The separator to use to separate the items.</param>
    /// <returns>A string representation of the collection, with the items separated by the specified separator.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or <paramref name="mapping"/> is null.</exception>
    public static string SeparateWith<T>(this IEnumerable<T> items, Func<T, string> mapping, string separator = ",")
    {
        ThrowHelper.ThrowIfNull(items, nameof(items));
        ThrowHelper.ThrowIfNull(mapping, nameof(mapping));

        return string.Join(separator, items.Select(mapping));
    }

    /// <summary>
    /// Converts the specified collection to a string, using the provided mapping function to convert each item to a string.
    /// Items are separated by <see cref="Environment.NewLine"/>.
    /// </summary>
    /// <typeparam name="T">The type of items in the collection.</typeparam>
    /// <param name="items">The collection to convert to a string.</param>
    /// <param name="mapping">The function to use to convert each item to a string.</param>
    /// <returns>A string representation of the collection.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="items"/> or <paramref name="mapping"/> is null.</exception>
    public static string ToString<T>(this IEnumerable<T> items, Func<T, string> mapping)
    {
        return SeparateWith(items, mapping, Environment.NewLine);
    }

    /// <summary>
    /// Executes a foreach operation on an <see cref="IEnumerable{T}"/> in which iterations may run in parallel asynchronously.
    /// This method acts as a polyfill to provide 'Parallel.ForEachAsync' functionality in .NET Standard 2.1 environments.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the source sequence.</typeparam>
    /// <param name="source">An enumerable data source to iterate over.</param>
    /// <param name="maxDegreeOfParallelism">The maximum number of concurrent tasks allowed to run at the same time. Must be greater than zero.</param>
    /// <param name="body">An asynchronous delegate that is invoked once per element in the data source.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the entire operation.</param>
    /// <returns>A <see cref="Task"/> that represents the completion of the entire asynchronous operation.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="body"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxDegreeOfParallelism"/> is less than or equal to zero.</exception>
    public static Task ForEachAsync<T>(
        this IEnumerable<T> source,
        int maxDegreeOfParallelism,
        Func<T, CancellationToken, Task> body,
        CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNull(source, nameof(source));
        ThrowHelper.ThrowIfNull(body, nameof(body));
        ThrowHelper.ThrowIfOutOfRange(maxDegreeOfParallelism <= 0,
            "Max degree of parallelism must be greater than zero.", nameof(maxDegreeOfParallelism));

        if (cancellationToken.IsCancellationRequested) return Task.FromCanceled(cancellationToken);
        var partitions = Partitioner.Create(source).GetPartitions(maxDegreeOfParallelism);

        var tasks = partitions.Select(partition => Task.Run(async () =>
        {
            using (partition)
            {
                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    if (!partition.MoveNext()) return;

                    await body(partition.Current, cancellationToken).ConfigureAwait(false);
                }
            }
        }));

        return Task.WhenAll(tasks);
    }
    #endregion
}
