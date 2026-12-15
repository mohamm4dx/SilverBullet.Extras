# JSON contracts and migration

[Guide](GUIDE.md) · [Serialization API](API.md#serialization) · [Contract tests](../tests/Serialization/JsonTests.cs)

## JSON Pointer

```csharp
using System.Text.Json;
using SilverBullet.Extras;

using var document = JsonDocument.Parse("""{"a/b":[{"~id":42}]}""");
if (document.RootElement.TryGetByPointer("/a~1b/0/~0id", out var id))
    Console.WriteLine(id.GetInt32()); // 42
```

`TryGetByPointer` uses the [RFC 6901 string form](https://www.rfc-editor.org/rfc/rfc6901#section-5), not JSONPath or URI fragments. `""` selects the root; `"/"` selects an empty property name. Escape `~` as `~0` and `/` as `~1`. Names are case-sensitive; System.Text.Json selects the last duplicate. Array indices are zero-based ASCII decimals without leading zeroes except `0`.

A present JSON `null` succeeds with `ValueKind.Null`. Missing keys, bad escapes, invalid array indices and null pointers return false with an undefined element. Results borrow the document: call `Clone()` before disposal if a value must outlive it.

## Serialization settings

Use `System.Text.Json.JsonSerializerOptions` rather than `JsonSerializerSettings`. The cached presets are read-only, not global mutable settings. The default helper overload does not automatically apply these presets.

```csharp
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using SilverBullet.Extras;

var resolver = new PrivateContractResolver();
resolver.Modifiers.Add(KnownTypeConverter.Apply);
var options = new JsonSerializerOptions(SerializerUtils.GetJsonSerializerSettings())
{
    TypeInfoResolver = resolver,
    PropertyNameCaseInsensitive = true
};
options.Converters.Add(new CustomDateTimeConverter { DateTimeFormat = "yyyy-MM-dd" });
```

## Select the contract

- `AbstractConverter<Invoice, Document>` maps an abstract `Document` to one `Invoice`. The concrete type comes **first**. `InterfaceConverter<IDocument, Invoice>` takes the contract **first**. Neither requires a discriminator.
- `ConcreteTypeConverter<Invoice>` matches all assignable interfaces and abstract bases. Use a narrower factory if two contracts need different mappings.
- A custom format such as `yyyy-MM-dd` discards the time and offset. Use the built-in round-trip representation when that information matters.
- Use `[JsonPropertyName("field")]` for mapped names and `[JsonIgnore]` for exclusions. Fields are not included by default. `PrivateContractResolver` opts in non-public properties and fields marked `[JsonIncludePrivate]`; do not mark secrets.
- Register `new InterfaceConverterFactory<IItem, Item>()` to bind a single concrete implementation. For polymorphism, use `[JsonDerivedType]` or the `KnownTypeConverter.Apply` modifier with explicit `[KnownType(typeof(Derived))]` declarations. The latter uses simple class names as discriminators, so use unique names. Method-based known types are unsupported.
- `JsonCreationConverter<T>.Create` receives a `JsonElement` and options. Construct the entire object there and clone any retained elements. Override `Write` for non-polymorphic values.
- Empty or whitespace text maps to `default` in `DeserializeObject<T>`. Invalid JSON throws `JsonException`. By default names are case-sensitive; comments, trailing commas and reference cycles are not accepted. Clone is a JSON round trip, not a general object graph copier.
- Treat previously stored payloads as a separate format: check names, dates, discriminator values and omitted defaults against representative production data before switching. Reflection-based contract discovery is not guaranteed trimming/AOT-safe.
