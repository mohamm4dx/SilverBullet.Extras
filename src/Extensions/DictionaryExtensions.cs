using System.Collections;

namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for dictionaries.
/// </summary>
public static class DictionaryExtensions
{
    #region Methods
    /// <summary>
    /// Merges two dictionaries into a single dictionary. If a key exists in both, the value from <paramref name="dictA"/> is kept.
    /// </summary>
    /// <typeparam name="TKey">Type of key.</typeparam>
    /// <typeparam name="TValue">Type of value.</typeparam>
    /// <param name="dictA">First dictionary.</param>
    /// <param name="dictB">Second dictionary.</param>
    /// <returns>A new dictionary containing keys and values from both input dictionaries.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="dictA"/> or <paramref name="dictB"/> is null.</exception>
    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(this Dictionary<TKey, TValue> dictA,
        Dictionary<TKey, TValue> dictB) where TKey : notnull where TValue : class
    {
        ThrowHelper.ThrowIfNull(dictA, nameof(dictA));
        ThrowHelper.ThrowIfNull(dictB, nameof(dictB));

        var result = new Dictionary<TKey, TValue>(dictA);
        foreach (var pair in dictB)
        {
            result.TryAdd(pair.Key, pair.Value);
        }
        return result;
    }

    /// <summary>
    /// Creates a shallow copy of the given dictionary. Keys and values are copied by reference.
    /// </summary>
    /// <typeparam name="TKey">Type of key.</typeparam>
    /// <typeparam name="TValue">Type of value.</typeparam>
    /// <param name="original">Original dictionary to clone.</param>
    /// <returns>A new dictionary with the same key-value pairs as the original.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="original"/> is null.</exception>
    public static Dictionary<TKey, TValue> Clone<TKey, TValue>(this Dictionary<TKey, TValue> original) where TKey : notnull where TValue : class
    {
        ThrowHelper.ThrowIfNull(original, nameof(original));

        return new Dictionary<TKey, TValue>(original);
    }

    /// <summary>
    /// Retrieves the key associated with a given value.
    /// </summary>
    /// <typeparam name="TKey">Type of key.</typeparam>
    /// <typeparam name="TValue">Type of value.</typeparam>
    /// <param name="dict">Dictionary to search.</param>
    /// <param name="val">Value to find the associated key for.</param>
    /// <returns>The first key whose value equals <paramref name="val"/>.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="dict"/> is null.</exception>
    /// <exception cref="KeyNotFoundException">No key has the given value.</exception>
    public static TKey GetKeyByValue<TKey, TValue>(this Dictionary<TKey, TValue> dict, TValue val) where TKey : notnull
    {
        ThrowHelper.ThrowIfNull(dict, nameof(dict));

        foreach (KeyValuePair<TKey, TValue> pair in dict)
        {
            if (EqualityComparer<TValue>.Default.Equals(pair.Value, val))
            {
                return pair.Key;
            }
        }
        ThrowHelper.Throw<KeyNotFoundException>("Value not in dictionary.");
        return default!;
    }

    /// <summary>
    /// Retrieves the value associated with a given key.
    /// </summary>
    /// <typeparam name="TKey">Type of key.</typeparam>
    /// <typeparam name="TValue">Type of value.</typeparam>
    /// <param name="dict">Dictionary to search.</param>
    /// <param name="key">Key to find the associated value for.</param>
    /// <returns>The value associated with the given key.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="dict"/> is null.</exception>
    /// <exception cref="KeyNotFoundException">The key is not in the dictionary.</exception>
    public static TValue GetValueByKey<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key) where TKey : notnull
    {
        ThrowHelper.ThrowIfNull(dict, nameof(dict));

        if (dict.TryGetValue(key, out TValue? value))
        {
            return value;
        }
        ThrowHelper.Throw<KeyNotFoundException>("Key not in dictionary.");
        return default!;
    }

    /// <summary>
    /// Removes all entries whose value equals the given value.
    /// </summary>
    /// <typeparam name="TKey">The type of the key.</typeparam>
    /// <typeparam name="TValue">The type of the value.</typeparam>
    /// <param name="dict">The dictionary to remove the value from.</param>
    /// <param name="value">The value to remove.</param>
    /// <param name="throwException">If true, throws an exception if the value is not found. Otherwise, returns false.</param>
    /// <returns>True if at least one entry was removed; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="dict"/> is null.</exception>
    /// <exception cref="KeyNotFoundException">Thrown if <paramref name="throwException"/> is true and the value is not found.</exception>
    public static bool RemoveByValue<TKey, TValue>(this Dictionary<TKey, TValue> dict, TValue value, bool throwException = false) where TKey : notnull
    {
        ThrowHelper.ThrowIfNull(dict, nameof(dict));

        var keys = dict
            .Where(kvp => EqualityComparer<TValue>.Default.Equals(kvp.Value, value))
            .Select(kvp => kvp.Key)
            .ToList();

        if (keys.Count == 0)
        {
            if (throwException)
            {
                ThrowHelper.Throw<KeyNotFoundException>("Value not in dictionary.");
            }
            return false;
        }

        foreach (var key in keys)
        {
            dict.Remove(key);
        }
        return true;
    }

    /// <summary>
    /// Casts a non-generic dictionary to the desired Dictionary type.
    /// </summary>
    /// <typeparam name="TKey">The target Key type.</typeparam>
    /// <typeparam name="TValue">The target value type.</typeparam>
    /// <param name="dictionary">The dictionary to cast.</param>
    /// <returns>A new dictionary containing the input entries, cast to the provided types.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="dictionary"/> is null.</exception>
    /// <exception cref="InvalidCastException">An entry's key or value cannot be cast to the target type.</exception>
    public static Dictionary<TKey, TValue> CastDictionary<TKey, TValue>(this IDictionary dictionary) where TKey : notnull
    {
        ThrowHelper.ThrowIfNull(dictionary, nameof(dictionary));

        var output = new Dictionary<TKey, TValue>(dictionary.Count);
        foreach (DictionaryEntry entry in dictionary)
        {
            output.Add((TKey)entry.Key, (TValue)entry.Value!);
        }
        return output;
    }

    /// <summary>
    /// Converts a dynamic dictionary to a strongly-typed dictionary.
    /// </summary>
    /// <param name="source">The dictionary to convert.</param>
    /// <returns>A strongly-typed dictionary containing the same key-value pairs as the input dictionary, or null if <paramref name="source"/> is null.</returns>
    [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(source))]
    public static IDictionary<string, object>? ToStronglyTypedDictionary(this IDictionary<string, object>? source) => source?.ToDictionary(
        keySelector => keySelector.Key,
        elementSelector =>
        {
            object value = elementSelector.Value;
            // If it is another dictionary (for example an ExpandoObject), convert it recursively.
            if (value is IDictionary<string, object> dictionary)
            {
                return dictionary.ToStronglyTypedDictionary()!;
            }
            // string implements IEnumerable, so handle it first.
            if (value is string stringValue)
            {
                return stringValue;
            }
            // If it is an enumerable, convert any ExpandoObjects inside it. ToList materializes the result once.
            if (value is IEnumerable enumerable)
            {
                return Enumerable.Cast<object>(enumerable)
                    .Select(element => element is IDictionary<string, object> expando
                        ? expando.ToStronglyTypedDictionary()!
                        : element)
                    .ToList();
            }
            return value;
        });

    /// <summary>
    /// Converts a dictionary to a generic <see cref="Dictionary{TKey, TValue}"/>,
    /// safely handling common dictionary types or throwing an exception for unsupported types.
    /// </summary>
    /// <param name="dict">The dictionary object to be converted or checked.</param>
    /// <returns>A generic dictionary with object keys and values. An empty dictionary if <paramref name="dict"/> is null.</returns>
    /// <exception cref="InvalidCastException">Thrown if the input object is not a supported dictionary type.</exception>
    public static Dictionary<object, object> ToObjectDictionary(this IDictionary? dict)
    {
        if (dict is null)
        {
            return new Dictionary<object, object>();
        }

        // Case 1: Already the target type.
        if (dict is Dictionary<object, object> genericDict)
        {
            return genericDict;
        }

        // Case 2: Common type <string, string>.
        if (dict is Dictionary<string, string> stringDict)
        {
            return stringDict.ToDictionary(k => (object)k.Key, k => (object)k.Value);
        }

        // Case 3: Common type <string, object>.
        if (dict is Dictionary<string, object> stringObjectDict)
        {
            return stringObjectDict.ToDictionary(k => (object)k.Key, k => k.Value);
        }

        // Case 4: Any other generic Dictionary<K, V>.
        if (dict.GetType() is { IsGenericType: true } dictType
            && dictType.GetGenericTypeDefinition() == typeof(Dictionary<,>))
        {
            var resultDict = new Dictionary<object, object>(dict.Count);
            foreach (DictionaryEntry entry in dict)
            {
                resultDict[entry.Key] = entry.Value!;
            }
            return resultDict;
        }

        throw ThrowHelper.InvalidCast($"Input object is not a supported dictionary type. Actual type: {dict.GetType().Name}");
    }
    #endregion
}
