using System.Text.Json;
using System.Text.Json.Serialization;

namespace SilverBullet.Extras;

/// <summary>Builds a result from a complete JSON value instead of individual reader tokens.</summary>
/// <typeparam name="T">The result contract returned to the serializer.</typeparam>
public abstract class JsonCreationConverter<T> : JsonConverter<T>
{
    #region Methods
    /// <summary>Constructs the entire result. Clone retained elements before returning.</summary>
    /// <param name="objectType">Requested deserialization type.</param>
    /// <param name="element">Root value, valid only during this call.</param>
    /// <param name="options">Options for reading nested values.</param>
    /// <returns>The fully initialized value.</returns>
    protected abstract T Create(Type objectType, JsonElement element, JsonSerializerOptions options);

    /// <summary>Buffers one JSON value and releases its document after construction.</summary>
    public sealed override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        return Create(typeToConvert, document.RootElement, options);
    }

    /// <summary>Writes null or delegates to the runtime type's converter.</summary>
    /// <exception cref="JsonException">The runtime type equals the declared type. Override this method to avoid recursion.</exception>
    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
    {
        if (value is null) { writer.WriteNullValue(); return; }
        Type runtimeType = value.GetType();
        if (runtimeType == typeof(T))
            throw new JsonException("Override Write for non-polymorphic contracts.");
        JsonSerializer.Serialize(writer, value, runtimeType, options);
    }
    #endregion
}
