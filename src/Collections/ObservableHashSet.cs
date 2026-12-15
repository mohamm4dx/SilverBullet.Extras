using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace SilverBullet.Extras;

/// <summary>
/// Represents a collection with no duplicate elements that provides notifications
/// when items get added, removed, or when the whole list is refreshed.
/// Adding an item that is already present is ignored without an error.
/// </summary>
/// <typeparam name="T">The type of elements in the collection.</typeparam>
public sealed class ObservableHashSet<T> : ObservableCollection<T>
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="ObservableHashSet{T}"/> class.
    /// </summary>
    public ObservableHashSet()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ObservableHashSet{T}"/> class using a custom comparer function.
    /// </summary>
    /// <param name="comparer">
    /// The custom comparer function. It returns <c>true</c> when the item is considered a duplicate of an existing one.
    /// </param>
    public ObservableHashSet(Func<ObservableHashSet<T>, T, bool>? comparer)
    {
        Comparer = comparer;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ObservableHashSet{T}"/> class with a collection of items.
    /// </summary>
    /// <param name="collection">The collection of items to initialize with. A <c>null</c> value adds nothing.</param>
    /// <param name="comparer">
    /// The custom comparer function. It returns <c>true</c> when the item is considered a duplicate of an existing one.
    /// </param>
    public ObservableHashSet(IEnumerable<T>? collection, Func<ObservableHashSet<T>, T, bool>? comparer = null)
    {
        Comparer = comparer;
        if (collection is not null)
        {
            foreach (var item in collection)
            {
                Add(item);
            }
        }
    }
    #endregion

    #region Properties
    /// <summary>
    /// Gets the custom comparer function to determine item equality, or <c>null</c> if none was supplied.
    /// </summary>
    public Func<ObservableHashSet<T>, T, bool>? Comparer { get; }
    #endregion

    #region Methods
    /// <inheritdoc/>
    protected override void InsertItem(int index, T item)
    {
        // Check for duplicates before inserting
        if (Contains(item) || (Comparer is not null && Comparer.Invoke(this, item)))
        {
            return; // Ignore duplicate
        }

        base.InsertItem(index, item);
    }

    /// <inheritdoc/>
    protected override void SetItem(int index, T item)
    {
        int i = IndexOf(item);
        // If the item exists and it's NOT the item we are currently replacing
        if (i >= 0 && i != index)
        {
            return; // Ignore duplicate
        }

        base.SetItem(index, item);
    }

    /// <inheritdoc/>
    protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
    {
        Unsubscribe(e.OldItems);
        Subscribe(e.NewItems);
        base.OnCollectionChanged(e);
    }

    /// <inheritdoc/>
    protected override void ClearItems()
    {
        // Unsubscribe before clearing
        foreach (T element in this)
        {
            if (element is INotifyPropertyChanged notifier)
                notifier.PropertyChanged -= ContainedElementChanged;
        }

        base.ClearItems();
    }

    /// <summary>Subscribes to the <see cref="INotifyPropertyChanged.PropertyChanged"/> event of elements in the list.</summary>
    private void Subscribe(IList? list)
    {
        if (list is not null)
        {
            foreach (T element in list)
            {
                if (element is INotifyPropertyChanged notifier)
                    notifier.PropertyChanged += ContainedElementChanged;
            }
        }
    }

    /// <summary>Unsubscribes from the <see cref="INotifyPropertyChanged.PropertyChanged"/> event of elements in the list.</summary>
    private void Unsubscribe(IList? list)
    {
        if (list is not null)
        {
            foreach (T element in list)
            {
                if (element is INotifyPropertyChanged notifier)
                    notifier.PropertyChanged -= ContainedElementChanged;
            }
        }
    }

    /// <summary>
    /// Handles the <see cref="INotifyPropertyChanged.PropertyChanged"/> event of the contained element.
    /// </summary>
    private void ContainedElementChanged(object? sender, PropertyChangedEventArgs e)
    {
        // Propagate property changes of items to the collection's observers
        OnPropertyChanged(e);
    }
    #endregion
}
