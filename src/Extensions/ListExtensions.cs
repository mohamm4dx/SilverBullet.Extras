namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for lists.
/// </summary>
public static class ListExtensions
{
    #region Methods
    /// <summary>
    /// Randomizes the elements in a list using the Fisher-Yates algorithm.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="list">The list to shuffle.</param>
    /// <param name="rng">The random number generator to use. If null, uses <see cref="Randomizer.Instance"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="list"/> is null.</exception>
    public static void Shuffle<T>(this IList<T> list, Random? rng = null)
    {
        ThrowHelper.ThrowIfNull(list, nameof(list));

        var rand = rng ?? Randomizer.Instance;
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rand.Next(n + 1);
            (list[k], list[n]) = (list[n], list[k]);
        }
    }

    /// <summary>
    /// Creates a new list with the same elements as the original sequence.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="source">The original sequence to clone.</param>
    /// <returns>A new <see cref="List{T}"/> with the same elements.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> is null.</exception>
    public static List<T> Clone<T>(this IEnumerable<T> source)
    {
        ThrowHelper.ThrowIfNull(source, nameof(source));

        return [.. source];
    }

    /// <summary>
    /// Moves an element in the list to a new position.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="list">The list containing the element to move.</param>
    /// <param name="oldIndex">The index of the element to move.</param>
    /// <param name="newIndex">The index to move the element to.</param>
    /// <exception cref="ArgumentNullException"><paramref name="list"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An index is outside the list bounds.</exception>
    public static void Move<T>(this List<T> list, int oldIndex, int newIndex)
    {
        ThrowHelper.ThrowIfNull(list, nameof(list));

        var count = list.Count;
        ThrowHelper.ThrowIfOutOfRange(oldIndex, 0, count - 1, paramName: nameof(oldIndex));
        ThrowHelper.ThrowIfOutOfRange(newIndex, 0, count - 1, paramName: nameof(newIndex));

        if (oldIndex == newIndex) return;

        // Removing first, then inserting at newIndex places the item at newIndex in the final list.
        T item = list[oldIndex];
        list.RemoveAt(oldIndex);
        list.Insert(newIndex, item);
    }

    /// <summary>
    /// Moves a specified element to a new index within the list.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="list">The list containing the element to move.</param>
    /// <param name="item">The element to move. May be null for reference types.</param>
    /// <param name="newIndex">The new index to move the element to.</param>
    /// <exception cref="ArgumentNullException"><paramref name="list"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="item"/> is not in the list.</exception>
    public static void Move<T>(this List<T> list, T item, int newIndex)
    {
        ThrowHelper.ThrowIfNull(list, nameof(list));

        int oldIndex = list.IndexOf(item);
        ThrowHelper.ThrowIfEquals(oldIndex, -1, "Item not found in the list.", nameof(item));

        list.Move(oldIndex, newIndex);
    }

    /// <summary>
    /// Moves an element in the list one position up (towards index 0).
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="list">The list containing the element to move.</param>
    /// <param name="item">The element to move up. May be null for reference types.</param>
    /// <exception cref="ArgumentNullException"><paramref name="list"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="item"/> is not in the list.</exception>
    /// <exception cref="InvalidOperationException">The element is already at the top.</exception>
    public static void MoveUp<T>(this List<T> list, T item)
    {
        ThrowHelper.ThrowIfNull(list, nameof(list));

        int index = list.IndexOf(item);
        ThrowHelper.ThrowIfEquals(index, -1, "Item not found in the list.", nameof(item));
        ThrowHelper.ThrowIfInvalidOperation(index == 0, "The element is already at the top.");

        list.Move(index, index - 1);
    }

    /// <summary>
    /// Moves an element in the list one position down (away from index 0).
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="list">The list containing the element to move.</param>
    /// <param name="item">The element to move down. May be null for reference types.</param>
    /// <exception cref="ArgumentNullException"><paramref name="list"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="item"/> is not in the list.</exception>
    /// <exception cref="InvalidOperationException">The element is already at the bottom.</exception>
    public static void MoveDown<T>(this List<T> list, T item)
    {
        ThrowHelper.ThrowIfNull(list, nameof(list));

        int index = list.IndexOf(item);
        ThrowHelper.ThrowIfEquals(index, -1, "Item not found in the list.", nameof(item));
        ThrowHelper.ThrowIfInvalidOperation(index == list.Count - 1, "The element is already at the bottom.");

        list.Move(index, index + 1);
    }

    /// <summary>
    /// Searches for the specified item and returns the zero-based index of the first occurrence
    /// within the entire <see cref="IReadOnlyList{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="list">The read-only list to search in.</param>
    /// <param name="item">The object to locate in the list. The value can be <see langword="null"/> for reference types.</param>
    /// <param name="comparer">
    /// An optional custom equality comparer. If <see langword="null"/>,
    /// <see cref="EqualityComparer{T}.Default"/> is used.
    /// </param>
    /// <returns>
    /// The zero-based index of the first occurrence of <paramref name="item"/>, if found; otherwise, <c>-1</c>.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="list"/> is null.</exception>
    public static int IndexOf<T>(
        this IReadOnlyList<T> list,
        T item,
        IEqualityComparer<T>? comparer = null)
    {
        ThrowHelper.ThrowIfNull(list, nameof(list));

        comparer ??= EqualityComparer<T>.Default;

        int count = list.Count;
        for (int i = 0; i < count; i++)
        {
            if (comparer.Equals(list[i], item))
            {
                return i;
            }
        }

        return -1;
    }

    /// <summary>
    /// Searches for an element that matches the conditions defined by the specified predicate,
    /// and returns the zero-based index of the first occurrence within the entire <see cref="IReadOnlyList{T}"/>.
    /// </summary>
    /// <typeparam name="T">The type of elements in the list.</typeparam>
    /// <param name="list">The read-only list to search in.</param>
    /// <param name="predicate">The <see cref="Predicate{T}"/> that defines the conditions of the element to search for.</param>
    /// <returns>
    /// The zero-based index of the first element matching <paramref name="predicate"/>, if found; otherwise, <c>-1</c>.
    /// </returns>
    /// <exception cref="ArgumentNullException"><paramref name="list"/> or <paramref name="predicate"/> is null.</exception>
    public static int FindIndex<T>(
        this IReadOnlyList<T> list,
        Predicate<T> predicate)
    {
        ThrowHelper.ThrowIfNull(list, nameof(list));
        ThrowHelper.ThrowIfNull(predicate, nameof(predicate));

        int count = list.Count;
        for (int i = 0; i < count; i++)
        {
            if (predicate(list[i]))
            {
                return i;
            }
        }

        return -1;
    }
    #endregion
}
