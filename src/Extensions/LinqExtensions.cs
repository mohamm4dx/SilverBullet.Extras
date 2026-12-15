namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for LINQ operations, allowing you to perform common query operations in a more concise and readable way.
/// </summary>
public static class LinqExtensions
{
    #region Methods
    /// <summary>
    /// Wraps the specified item in an enumerable, allowing it to be treated as a collection.
    /// This can be useful when you need to perform a LINQ operation on a single item.
    /// </summary>
    /// <typeparam name="T">The type of the item to wrap.</typeparam>
    /// <param name="item">The item to wrap in an enumerable.</param>
    /// <returns>An enumerable containing the specified item.</returns>
    public static IEnumerable<T> Yield<T>(this T item)
    {
        yield return item;
    }

    /// <summary>
    /// Yields the item if it satisfies the specified predicate, allowing you to filter out items that don't meet a certain condition.
    /// </summary>
    /// <typeparam name="T">The type of the item to yield.</typeparam>
    /// <param name="item">The item to yield if it satisfies the predicate.</param>
    /// <param name="predicate">The predicate to apply to the item.</param>
    /// <returns>An enumerable containing the item if it satisfies the predicate, or an empty enumerable otherwise.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="predicate"/> is null.</exception>
    public static IEnumerable<T> YieldIf<T>(this T item, Func<T, bool> predicate)
    {
        ThrowHelper.ThrowIfNull(predicate, nameof(predicate));

        return predicate(item) ? item.Yield() : Enumerable.Empty<T>();
    }

    /// <summary>
    /// Determines if the first sequence starts with the elements of the second sequence, allowing you to compare the beginning of two sequences.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequences.</typeparam>
    /// <param name="first">The first sequence to compare.</param>
    /// <param name="second">The second sequence to compare.</param>
    /// <returns>True if the first sequence starts with the elements of the second sequence, false otherwise.</returns>
    /// <exception cref="ArgumentNullException">Thrown if either of the input sequences is null.</exception>
    public static bool StartsWith<T>(this IEnumerable<T> first, IEnumerable<T> second)
    {
        ThrowHelper.ThrowIfNull(first, nameof(first));
        ThrowHelper.ThrowIfNull(second, nameof(second));

        var comparer = EqualityComparer<T>.Default;
        using var fenum = first.GetEnumerator();
        using var senum = second.GetEnumerator();

        while (fenum.MoveNext())
        {
            if (!senum.MoveNext()) return true;

            if (!comparer.Equals(fenum.Current, senum.Current)) return false;
        }
        return !senum.MoveNext();
    }

    /// <summary>
    /// Bypasses a specified number of elements in a sequence and then returns the remaining elements, allowing you to skip over a certain number of items.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <param name="source">The source sequence to skip elements from.</param>
    /// <param name="count">The number of elements to skip. Values less than or equal to zero skip nothing.</param>
    /// <returns>An enumerable containing the remaining elements after skipping the specified count.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is null.</exception>
    /// <remarks>
    /// If the count is within the range of an integer, this method uses the built-in Skip method for better performance.
    /// Otherwise, it uses a custom iterator to skip the specified number of elements.
    /// </remarks>
    public static IEnumerable<T> LongSkip<T>(this IEnumerable<T> source, long count)
    {
        ThrowHelper.ThrowIfNull(source, nameof(source));

        return count <= 0 ? source :
            count <= int.MaxValue ? source.Skip((int)count) :
            LongSkipIterator(source, count);
    }

    /// <summary>
    /// Returns a specified number of contiguous elements from the start of a sequence,
    /// allowing you to take a certain number of items.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <param name="source">The source sequence to take elements from.</param>
    /// <param name="count">The number of elements to take. Values less than or equal to zero yield nothing.</param>
    /// <returns>An enumerable containing the specified number of elements from the start of the sequence.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is null.</exception>
    /// <remarks>
    /// If the count is within the range of an integer, this method uses the built-in Take method for better performance.
    /// Otherwise, it uses a custom iterator to take the specified number of elements.
    /// </remarks>
    public static IEnumerable<T> LongTake<T>(this IEnumerable<T> source, long count)
    {
        ThrowHelper.ThrowIfNull(source, nameof(source));

        return count <= 0 ? Enumerable.Empty<T>() :
            count <= int.MaxValue ? source.Take((int)count) :
            LongTakeIterator(source, count);
    }

    /// <summary>
    /// An iterator that skips a specified number of elements in a sequence and then returns the remaining elements.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <param name="source">The source sequence to skip elements from.</param>
    /// <param name="count">The number of elements to skip.</param>
    /// <returns>An enumerable containing the remaining elements after skipping the specified count.</returns>
    public static IEnumerable<T> LongSkipIterator<T>(this IEnumerable<T> source, long count)
    {
        long current = 0;
        foreach (var item in source)
        {
            if (++current > count) yield return item;
        }
    }

    /// <summary>
    /// An iterator that returns a specified number of contiguous elements from the start of a sequence.
    /// </summary>
    /// <typeparam name="T">The type of the elements in the sequence.</typeparam>
    /// <param name="source">The source sequence to take elements from.</param>
    /// <param name="count">The number of elements to take.</param>
    /// <returns>An enumerable containing the specified number of elements from the start of the sequence.</returns>
    public static IEnumerable<T> LongTakeIterator<T>(this IEnumerable<T> source, long count)
    {
        if (count <= 0) yield break;

        long current = 0;
        foreach (var item in source)
        {
            yield return item;
            if (++current >= count) yield break;
        }
    }

    /// <summary>
    /// Generates a sequence of long integers within a specified range.
    /// Allows starting from numbers larger than int.MaxValue.
    /// </summary>
    /// <param name="start">The value of the first integer in the sequence.</param>
    /// <param name="count">The number of integers to generate.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> that contains a range of sequential long integers.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="count"/> is less than 0.</exception>
    public static IEnumerable<long> RangeLong(this long start, long count)
    {
        ThrowHelper.ThrowIfOutOfRange(count < 0, "Count cannot be less than 0.", nameof(count));

        return RangeLongIterator(start, count);
    }

    private static IEnumerable<long> RangeLongIterator(long start, long count)
    {
        for (long i = 0; i < count; i++)
        {
            yield return unchecked(start + i);
        }
    }
    #endregion
}
