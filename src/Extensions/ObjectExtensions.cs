using System.Text.Json;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for objects, including JSON-based cloning, property copying, fluent configuration, and casting.
/// </summary>
public static class ObjectExtensions
{
    #region Methods
    /// <summary>
    /// Creates a deep copy of the object using JSON serialization.
    /// </summary>
    /// <typeparam name="T">The type of the object being copied.</typeparam>
    /// <param name="source">The object instance to copy.</param>
    /// <param name="settings">Optional JSON contract and converters.</param>
    public static T? CloneJson<T>(this T source, JsonSerializerOptions? settings = null)
        => SerializerUtils.Clone(source, settings);

    /// <summary>
    /// Copies the readable public and non-public instance properties of the source object to matching writable properties on the destination object.
    /// Indexers are skipped.
    /// </summary>
    /// <param name="source">The source object to copy properties from.</param>
    /// <param name="destination">The destination object to copy properties to.</param>
    /// <param name="ignored">Names of properties to skip. May be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="destination"/> is null.</exception>
    public static void ClonePropertiesTo(this object source, object destination, params string[] ignored)
    {
        ThrowHelper.ThrowIfNull(source, nameof(source));
        ThrowHelper.ThrowIfNull(destination, nameof(destination));

        ignored ??= Array.Empty<string>();

        var destType = destination.GetType();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        foreach (var info in source.GetType().GetProperties(flags))
        {
            if (!info.CanRead || info.GetIndexParameters().Length > 0 || Array.IndexOf(ignored, info.Name) >= 0)
                continue;

            var property = destType.GetProperty(info.Name, flags);

            if (property is not null && property.CanWrite && property.GetIndexParameters().Length == 0
                && property.PropertyType.IsAssignableFrom(info.PropertyType))
            {
                property.SetValue(destination, info.GetValue(source));
            }
        }
    }

    /// <summary>
    /// Copies the readable properties of the source object to the destination object.
    /// This is the reverse of <see cref="ClonePropertiesTo"/>.
    /// </summary>
    /// <param name="destination">The destination object to copy properties to.</param>
    /// <param name="source">The source object to copy properties from.</param>
    /// <param name="ignored">Names of properties to skip. May be empty.</param>
    /// <exception cref="ArgumentNullException"><paramref name="destination"/> or <paramref name="source"/> is null.</exception>
    public static void ClonePropertiesFrom(this object destination, object source, params string[] ignored)
    {
        ThrowHelper.ThrowIfNull(destination, nameof(destination));
        ThrowHelper.ThrowIfNull(source, nameof(source));

        source.ClonePropertiesTo(destination, ignored);
    }

    /// <summary>
    /// Applies a configuration action to an object and returns the same object, for fluent use.
    /// </summary>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <param name="obj">The object to modify.</param>
    /// <param name="setter">The action to apply to the object. If null, nothing is applied.</param>
    /// <returns><paramref name="obj"/>, after <paramref name="setter"/> has run.</returns>
    public static T With<T>(this T obj, Action<T>? setter)
    {
        setter?.Invoke(obj);
        return obj;
    }

    /// <summary>
    /// Casts an object to the specified type.
    /// </summary>
    /// <typeparam name="T">The desired type to cast to.</typeparam>
    /// <param name="value">The object to be cast.</param>
    /// <returns>The casted object.</returns>
    /// <exception cref="InvalidCastException"><paramref name="value"/> is not of type <typeparamref name="T"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T Cast<T>(this object? value)
    {
        return (T)value!;
    }

    /// <summary>
    /// Casts an object to the specified reference type if possible.
    /// </summary>
    /// <typeparam name="T">The desired reference type to cast to.</typeparam>
    /// <param name="value">The object to be cast.</param>
    /// <returns>The casted object, or null if the cast is not possible.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T? CastAs<T>(this object? value) where T : class
    {
        return value as T;
    }
    #endregion
}
