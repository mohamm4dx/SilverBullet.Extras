namespace SilverBullet.Extras;

/// <summary>
/// Specifies the filter type or types associated with an enumeration or field.
/// </summary>
[AttributeUsage(AttributeTargets.Enum | AttributeTargets.Field, Inherited = true, AllowMultiple = false)]
public sealed class FilterTypeAttribute : Attribute
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="FilterTypeAttribute"/> class with a single filter type.
    /// </summary>
    /// <param name="type">The filter type to associate with the annotated item.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    public FilterTypeAttribute(Type type)
    {
        if (type is null)
        {
            throw new ArgumentNullException(nameof(type));
        }

        Type = type;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FilterTypeAttribute"/> class with a collection of filter types.
    /// </summary>
    /// <param name="types">The collection of filter types to associate with the annotated item.</param>
    /// <exception cref="ArgumentNullException"><paramref name="types"/> is <see langword="null"/>.</exception>
    public FilterTypeAttribute(Type[] types)
    {
        if (types is null)
        {
            throw new ArgumentNullException(nameof(types));
        }

        Types = types;
    }
    #endregion

    #region Fields
    /// <summary>
    /// The single filter type, or <see langword="null"/> when the collection constructor was used.
    /// </summary>
    public readonly Type? Type;

    /// <summary>
    /// The collection of filter types, or <see langword="null"/> when the single-type constructor was used.
    /// </summary>
    public readonly Type[]? Types;
    #endregion
}
