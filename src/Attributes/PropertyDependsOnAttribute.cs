namespace SilverBullet.Extras;

/// <summary>
/// Specifies that a property change depends on other properties. This can be useful for
/// cases where the value of one property changes due to the change in another property.
/// </summary>
[AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
public sealed class PropertyDependsOnAttribute : Attribute
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="PropertyDependsOnAttribute"/> class.
    /// </summary>
    /// <param name="dependsOnProperty">The name of the property on which the attributed property depends.</param>
    public PropertyDependsOnAttribute(string dependsOnProperty)
    {
        Dependence = dependsOnProperty;
    }
    #endregion

    #region Fields
    /// <summary>
    /// Gets the name of the property on which the attributed property depends.
    /// </summary>
    public readonly string Dependence;
    #endregion
}
