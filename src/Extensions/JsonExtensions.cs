using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace SilverBullet.Extras;

/// <summary>Resolves JSON Pointers and builds metadata modifiers for selected non-public members.</summary>
public static class JsonExtensions
{
    #region Constants
    private const BindingFlags PrivateInstance = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly;
    #endregion

    #region Methods
    /// <summary>Resolves an RFC 6901 JSON Pointer (string form) against a JSON value.</summary>
    /// <param name="root">Starting element, owned by its original document.</param>
    /// <param name="pointer">Empty for the root, or slash-separated tokens with ~0 and ~1 escapes.</param>
    /// <param name="value">The borrowed element on success, otherwise an undefined element.</param>
    /// <returns>True for a resolved value, including JSON null. False for an invalid pointer or missing value.</returns>
    /// <remarks>Object names are case-sensitive. Duplicate names resolve to the last occurrence as in JsonElement.TryGetProperty.</remarks>
    public static bool TryGetByPointer(this JsonElement root, string? pointer, out JsonElement value)
    {
        value = default;
        if (pointer is null || root.ValueKind == JsonValueKind.Undefined) return false;
        int offset = 0;
        while (offset < pointer.Length)
        {
            if (pointer[offset++] != '/') return false;
            int end = pointer.IndexOf('/', offset);
            if (end < 0) end = pointer.Length;
            var token = pointer.AsSpan(offset, end - offset);
            offset = end;
            if (root.ValueKind == JsonValueKind.Object)
            {
                if (token.IndexOf('~') >= 0)
                {
                    for (int i = 0; i < token.Length; i++)
                        if (token[i] == '~' && (++i == token.Length || token[i] is not ('0' or '1'))) return false;
                    token = token.ToString().Replace("~1", "/").Replace("~0", "~").AsSpan();
                }
                if (!root.TryGetProperty(token, out var child)) return false;
                root = child;
            }
            else if (root.ValueKind == JsonValueKind.Array)
            {
                if (token.IsEmpty || (token.Length > 1 && token[0] == '0')) return false;
                int index = 0;
                foreach (char c in token)
                {
                    int digit = c - '0';
                    if ((uint)digit > 9 || index > (int.MaxValue - digit) / 10) return false;
                    index = index * 10 + digit;
                }
                if (index >= root.GetArrayLength()) return false;
                root = root[index];
            }
            else return false;
        }
        value = root;
        return true;
    }

    /// <summary>Includes marked non-public instance fields and properties throughout the inheritance chain.</summary>
    /// <typeparam name="TAttribute">Attribute that opts a member into the JSON contract.</typeparam>
    public static Action<JsonTypeInfo> AddPrivateProperties<TAttribute>() where TAttribute : Attribute => info =>
    {
        if (info.Kind != JsonTypeInfoKind.Object) return;
        for (Type? type = info.Type; type != null && type != typeof(object); type = type.BaseType)
        {
            foreach (var property in type.GetProperties(PrivateInstance))
                if (property.IsDefined(typeof(TAttribute))) Add(info, property);
            foreach (var field in type.GetFields(PrivateInstance))
                if (field.IsDefined(typeof(TAttribute))) Add(info, field);
        }
    };

    /// <summary>Includes non-public instance properties declared directly on the supplied type for it and its descendants.</summary>
    /// <remarks>Prefer attribute-based selection if the type contains sensitive properties.</remarks>
    public static Action<JsonTypeInfo> AddPrivateProperties(Type declaredType) => info =>
    {
        if (info.Kind != JsonTypeInfoKind.Object || !declaredType.IsAssignableFrom(info.Type)) return;
        foreach (var property in declaredType.GetProperties(PrivateInstance)) Add(info, property);
    };

    /// <summary>Includes one named non-public instance property declared on the specified type.</summary>
    /// <exception cref="ArgumentException">The modifier runs on a matching contract but cannot find the property.</exception>
    public static Action<JsonTypeInfo> AddPrivateProperty(Type declaredType, string propertyName) => info =>
    {
        if (info.Kind != JsonTypeInfoKind.Object || !declaredType.IsAssignableFrom(info.Type)) return;
        Add(info, declaredType.GetProperty(propertyName, PrivateInstance)
            ?? throw new ArgumentException($"No private property {propertyName} on {declaredType}.", nameof(propertyName)));
    };

    /// <summary>Builds accessors and applies member-level naming, conversion and exclusion rules.</summary>
    private static void Add(JsonTypeInfo info, MemberInfo member)
    {
        var ignore = member.GetCustomAttribute<JsonIgnoreAttribute>()?.Condition;
        if (ignore == JsonIgnoreCondition.Always || info.Properties.Any(p => member.Equals(p.AttributeProvider))) return;
        var name = member.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name
            ?? info.Options.PropertyNamingPolicy?.ConvertName(member.Name) ?? member.Name;
        JsonPropertyInfo property;
        if (member is PropertyInfo p)
        {
            if (p.GetIndexParameters().Length != 0) return;
            property = info.CreateJsonPropertyInfo(p.PropertyType, name);
            if (p.CanRead) property.Get = p.GetValue;
            if (p.CanWrite) property.Set = p.SetValue;
        }
        else
        {
            var field = (FieldInfo)member;
            property = info.CreateJsonPropertyInfo(field.FieldType, name);
            property.Get = field.GetValue;
            if (!field.IsInitOnly) property.Set = field.SetValue;
        }
        property.AttributeProvider = member;
        property.IsRequired = member.IsDefined(typeof(JsonRequiredAttribute));
        property.NumberHandling = member.GetCustomAttribute<JsonNumberHandlingAttribute>()?.Handling;
        var converter = member.GetCustomAttribute<JsonConverterAttribute>();
        property.CustomConverter = converter?.ConverterType is Type type
            ? (JsonConverter?)Activator.CreateInstance(type) : converter?.CreateConverter(property.PropertyType);
        switch (ignore)
        {
            case JsonIgnoreCondition.Never: property.ShouldSerialize = (_, _) => true; break;
            case JsonIgnoreCondition.WhenWritingNull: property.ShouldSerialize = (_, value) => value != null; break;
            case JsonIgnoreCondition.WhenWritingDefault:
                var zero = property.PropertyType.IsValueType ? Activator.CreateInstance(property.PropertyType) : null;
                property.ShouldSerialize = (_, value) => !Equals(value, zero);
                break;
            case JsonIgnoreCondition.WhenWriting: property.Get = null; break;
            case JsonIgnoreCondition.WhenReading: property.Set = null; break;
        }
        info.Properties.Add(property);
    }
    #endregion
}
