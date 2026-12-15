using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Serialization;

namespace SilverBullet.Extras;

/// <summary>Provides reusable JSON presets, JSON round trips and file-based text and XML serialization.</summary>
public static class SerializerUtils
{
    #region Fields
    private static readonly JsonSerializerOptions Compact = Freeze(new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault });
    private static readonly JsonSerializerOptions Config = Freeze(new() { WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
    private static readonly JsonSerializerOptions Camel = Freeze(new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
    private static readonly JsonSerializerOptions Lower = Freeze(new() { PropertyNamingPolicy = new LowercasePropertyNamesContractResolver() });
    #endregion

    #region Methods
    // --- JSON ---
    /// <summary>Locks a preset after ensuring that a type resolver is available.</summary>
    private static JsonSerializerOptions Freeze(JsonSerializerOptions options)
    {
        options.MakeReadOnly(populateMissingResolver: true);
        return options;
    }

    /// <summary>Gets a shared read-only preset. Copy it before adding converters or changing settings.</summary>
    /// <param name="useConfigSettings">True for indented JSON omitting nulls; false for compact JSON omitting default values.</param>
    public static JsonSerializerOptions GetJsonSerializerSettings(bool useConfigSettings = false)
        => useConfigSettings ? Config : Compact;

    /// <summary>Serializes a value, using System.Text.Json defaults when no options are supplied.</summary>
    public static string SerializeObject(this object? value, JsonSerializerOptions? settings = null)
        => JsonSerializer.Serialize(value, settings);

    /// <summary>Deserializes one JSON value, returning the type default for null, empty or whitespace input.</summary>
    /// <exception cref="JsonException">The input is malformed or incompatible with the target contract.</exception>
    public static T? DeserializeObject<T>(this string? value, JsonSerializerOptions? settings = null)
        => string.IsNullOrWhiteSpace(value) ? default : JsonSerializer.Deserialize<T>(value, settings);

    /// <summary>Round-trips a value through UTF-8 JSON. State outside the JSON contract is not copied.</summary>
    public static T? Clone<T>(T type, JsonSerializerOptions? settings = null)
        => type is null ? default : JsonSerializer.Deserialize<T>(JsonSerializer.SerializeToUtf8Bytes(type, settings), settings);

    /// <summary>Serializes a value with camel-case property names.</summary>
    public static string SerializeCamelCase<T>(this T obj) => JsonSerializer.Serialize(obj, Camel);
    /// <summary>Serializes a value with invariant lowercase property names.</summary>
    public static string SerializeLowerCase<T>(this T obj) => JsonSerializer.Serialize(obj, Lower);

    // --- File ---
    /// <summary>Creates missing parent directories and asynchronously replaces the contents of a text file.</summary>
    /// <param name="path">Destination file path.</param>
    /// <param name="contents">Text to write.</param>
    /// <param name="cancellationToken">Token used to cancel the write.</param>
    public static Task WriteAllTextAsync(string path, string contents, CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path, paramName: nameof(path));
        if (cancellationToken.IsCancellationRequested) return Task.FromCanceled(cancellationToken);
        var file = new FileInfo(path);
        file.Directory?.Create();
        return File.WriteAllTextAsync(file.FullName, contents, cancellationToken);
    }

    /// <summary>Combines the supplied path components and writes the text to the resulting file.</summary>
    /// <param name="contents">Text to write, before the path components in this overload.</param>
    /// <param name="paths">Directory components followed by a file name.</param>
    public static Task WriteAllTextAsync(string contents, params string[] paths)
    {
        ThrowHelper.ThrowIfNullOrEmpty(paths, nameof(paths));
        return WriteAllTextAsync(Path.Combine(paths), contents, CancellationToken.None);
    }

    /// <summary>Writes an XML document, replacing the file unless append is requested.</summary>
    /// <remarks>Appending multiple documents does not produce one valid XML document.</remarks>
    public static void WriteToXmlFile<T>(string fileName, T objectToWrite, bool append = false) where T : new()
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(fileName);
        ThrowHelper.ThrowIfNull(objectToWrite, nameof(objectToWrite));
        var serializer = new XmlSerializer(typeof(T));
        using var writer = new StreamWriter(fileName, append);
        serializer.Serialize(writer, objectToWrite);
    }

    /// <summary>Reads a single XML document or returns a new instance when the file is absent.</summary>
    /// <exception cref="InvalidOperationException">The XML cannot be deserialized as the requested type.</exception>
    public static T ReadFromXmlFile<T>(string fileName) where T : new()
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(fileName);
        if (!File.Exists(fileName)) return new T();
        using var reader = File.OpenRead(fileName);
        return new XmlSerializer(typeof(T)).Deserialize(reader) is T result ? result
            : throw new InvalidOperationException($"Invalid XML for {typeof(T).Name}.");
    }
    #endregion
}
