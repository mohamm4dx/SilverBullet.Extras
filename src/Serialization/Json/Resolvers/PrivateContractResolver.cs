using System.Text.Json.Serialization.Metadata;

namespace SilverBullet.Extras;

/// <summary>Adds non-public fields and properties marked with <see cref="JsonIncludePrivateAttribute"/> to JSON contracts.</summary>
public sealed class PrivateContractResolver : DefaultJsonTypeInfoResolver
{
    #region Constructor
    /// <summary>Registers the opt-in member modifier for this resolver.</summary>
    public PrivateContractResolver() => Modifiers.Add(JsonExtensions.AddPrivateProperties<JsonIncludePrivateAttribute>());
    #endregion

    #region Properties
    /// <summary>Gets the shared resolver. Create a separate instance when adding custom modifiers.</summary>
    public static PrivateContractResolver Instance { get; } = new();
    #endregion
}
