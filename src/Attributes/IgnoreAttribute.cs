namespace SilverBullet.Extras;

/// <summary>
/// Marks properties, fields, or parameters that should be ignored.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class IgnoreAttribute : Attribute
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="IgnoreAttribute"/> class with a single type to ignore.
    /// </summary>
    /// <param name="type">The type to be ignored.</param>
    /// <exception cref="ArgumentNullException"><paramref name="type"/> is <see langword="null"/>.</exception>
    public IgnoreAttribute(Type type)
    {
        if (type is null)
        {
            throw new ArgumentNullException(nameof(type));
        }

        Type = type;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="IgnoreAttribute"/> class with a list of types to ignore.
    /// </summary>
    /// <param name="types">The types to be ignored.</param>
    /// <exception cref="ArgumentNullException"><paramref name="types"/> is <see langword="null"/>.</exception>
    public IgnoreAttribute(Type[] types)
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
    /// The type to ignore, or <see langword="null"/> when the collection constructor was used.
    /// </summary>
    public readonly Type? Type;

    /// <summary>
    /// The types to ignore, or <see langword="null"/> when the single-type constructor was used.
    /// </summary>
    public readonly Type[]? Types;
    #endregion
}
