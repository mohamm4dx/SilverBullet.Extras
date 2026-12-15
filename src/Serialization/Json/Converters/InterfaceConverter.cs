using System.Text.Json;
using System.Text.Json.Serialization;

namespace SilverBullet.Extras;

/// <summary>Maps an interface or base contract to a single implementation without a discriminator.</summary>
/// <typeparam name="TInterface">The declared JSON contract.</typeparam>
/// <typeparam name="TConcrete">The type used for both serialization and deserialization.</typeparam>
public class InterfaceConverter<TInterface, TConcrete> : JsonConverter<TInterface> where TConcrete : TInterface
{
    #region Constructor
    /// <summary>Validates the implementation before the converter is used.</summary>
    /// <exception cref="ArgumentException">The implementation is abstract or identical to the contract.</exception>
    public InterfaceConverter()
    {
        if (typeof(TInterface) == typeof(TConcrete) || typeof(TConcrete).IsAbstract)
            throw new ArgumentException("Choose a distinct concrete implementation.");
    }
    #endregion

    #region Methods
    /// <summary>Reads the current JSON value using the concrete contract and the caller's options.</summary>
    public override TInterface? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => JsonSerializer.Deserialize<TConcrete>(ref reader, options);

    /// <summary>Writes the value using the configured implementation's contract.</summary>
    /// <exception cref="JsonException">The value does not implement the configured concrete type.</exception>
    public override void Write(Utf8JsonWriter writer, TInterface value, JsonSerializerOptions options)
    {
        if (value is not TConcrete concrete) throw new JsonException($"Expected {typeof(TConcrete)}.");
        JsonSerializer.Serialize(writer, concrete, options);
    }
    #endregion
}
