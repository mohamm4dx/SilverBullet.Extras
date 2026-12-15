using System.Text.Json;
using System.Text.Json.Serialization;

namespace SilverBullet.Extras;

/// <summary>Creates bindings for all abstract contracts assignable from a single implementation.</summary>
/// <typeparam name="TConcrete">Non-abstract implementation to use for matching contracts.</typeparam>
/// <remarks>Use InterfaceConverterFactory instead to restrict matching to one declared type.</remarks>
public sealed class ConcreteTypeConverter<TConcrete> : JsonConverterFactory
{
    #region Methods
    /// <summary>Checks whether the implementation satisfies the requested interface or abstract base class.</summary>
    public override bool CanConvert(Type typeToConvert) => typeToConvert.IsAbstract && typeToConvert.IsAssignableFrom(typeof(TConcrete));

    /// <summary>Constructs a closed interface converter for the requested contract.</summary>
    /// <exception cref="NotSupportedException">The requested type is not a matching abstract contract.</exception>
    public override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
    {
        if (!CanConvert(typeToConvert)) throw new NotSupportedException(typeToConvert.FullName);
        var converter = typeof(InterfaceConverter<,>).MakeGenericType(typeToConvert, typeof(TConcrete));
        return (JsonConverter)Activator.CreateInstance(converter)!;
    }
    #endregion
}
