using System.Text.Json;
using System.Text.Json.Serialization;

namespace SilverBullet.Extras;

/// <summary>Creates JSON converters for one explicitly selected contract, not its derived types.</summary>
/// <typeparam name="TInterface">Declared interface or base type to match.</typeparam>
/// <typeparam name="TImplementation">Distinct concrete type used to read and write the contract.</typeparam>
public class InterfaceConverterFactory<TInterface, TImplementation> : JsonConverterFactory where TImplementation : TInterface
{
    #region Properties
    /// <summary>Gets the concrete type used for the JSON payload.</summary>
    public Type ImplementationType => typeof(TImplementation);
    /// <summary>Gets the declared type matched by this factory.</summary>
    public Type InterfaceType => typeof(TInterface);
    #endregion

    #region Methods
    /// <summary>Returns true only for the exact declared contract.</summary>
    public override bool CanConvert(Type typeToConvert) => typeToConvert == InterfaceType;
    /// <summary>Creates a converter for the configured contract and implementation pair.</summary>
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
        => new InterfaceConverter<TInterface, TImplementation>();
    #endregion
}
