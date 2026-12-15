using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace SilverBullet.Extras;

/// <summary>Register Apply as a resolver modifier; only declared KnownType(Type) contracts are accepted.</summary>
public static class KnownTypeConverter
{
    #region Methods
    /// <summary>Adds directly declared known types as derived JSON contracts, using their simple names as discriminators.</summary>
    /// <param name="info">Object metadata to modify. Existing polymorphism settings take precedence.</param>
    /// <exception cref="NotSupportedException">A known type uses a method instead of a type literal.</exception>
    public static void Apply(JsonTypeInfo info)
    {
        if (info.Kind != JsonTypeInfoKind.Object || info.PolymorphismOptions != null) return;
        foreach (var attribute in info.Type.GetCustomAttributes<KnownTypeAttribute>(inherit: false))
        {
            var derived = attribute.Type ?? throw new NotSupportedException("Method-based KnownType declarations are not supported.");
            info.PolymorphismOptions ??= new JsonPolymorphismOptions();
            info.PolymorphismOptions.DerivedTypes.Add(new JsonDerivedType(derived, derived.Name));
        }
    }
    #endregion
}
