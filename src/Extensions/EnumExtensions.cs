using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for enums.
/// </summary>
public static class EnumExtensions
{
    #region Methods
    /// <summary>
    /// Retrieves the description of an enum value, prioritizing <see cref="DisplayAttribute"/> (with <see cref="DisplayAttribute.ShortName"/> if available),
    /// then falling back to <see cref="DescriptionAttribute"/>. If neither is present, returns the enum value's name.
    /// </summary>
    /// <param name="enumObj">The enum instance.</param>
    /// <returns>The description or the enum name if no description attribute is found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="enumObj"/> is null.</exception>
    public static string GetDescription(this Enum enumObj)
    {
        ThrowHelper.ThrowIfNull(enumObj, nameof(enumObj));

        var name = enumObj.ToString();
        var field = enumObj.GetType().GetField(name);
        var attributes = field?.GetCustomAttributes(false) ?? Array.Empty<object>();

        var display = attributes.OfType<DisplayAttribute>().FirstOrDefault();
        if (display != null)
        {
            return !string.IsNullOrWhiteSpace(display.ShortName) ? display.ShortName! : (display.Name ?? name);
        }

        var description = attributes.OfType<DescriptionAttribute>().FirstOrDefault();
        return description?.Description ?? name;
    }

    /// <summary>
    /// Retrieves a custom attribute of the specified type from the enum value's field.
    /// </summary>
    /// <param name="enumObj">The enum instance.</param>
    /// <param name="attribute">The type of custom attribute to retrieve.</param>
    /// <returns>The custom attribute instance, or null if not found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="enumObj"/> or <paramref name="attribute"/> is null.</exception>
    public static object? GetCustomAttribute(this Enum enumObj, Type attribute)
    {
        ThrowHelper.ThrowIfNull(enumObj, nameof(enumObj));
        ThrowHelper.ThrowIfNull(attribute, nameof(attribute));

        var field = enumObj.GetType().GetField(enumObj.ToString());
        var attributes = field?.GetCustomAttributes(false);
        return attributes?.FirstOrDefault(a => attribute.IsInstanceOfType(a));
    }

    /// <summary>
    /// Retrieves a custom attribute of the specified type from the enum value's field.
    /// </summary>
    /// <typeparam name="TAttribute">The type of attribute to retrieve.</typeparam>
    /// <param name="enumObj">The enum instance.</param>
    /// <returns>The attribute instance, or null if not found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="enumObj"/> is null.</exception>
    public static TAttribute? GetCustomAttribute<TAttribute>(this Enum enumObj) where TAttribute : Attribute
    {
        return GetCustomAttribute(enumObj, typeof(TAttribute)) as TAttribute;
    }

    /// <summary>
    /// Gets the description for a specific enum value.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="enumValue">The enum instance.</param>
    /// <returns>The description text, or the enum name if no description attribute is found.</returns>
    public static string ToDescription<TEnum>(this TEnum enumValue) where TEnum : struct, Enum
    {
        return enumValue.GetDescription();
    }

    /// <summary>
    /// Retrieves the enum value from its description.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="value">The description string.</param>
    /// <returns>The enum value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="value"/> is null.</exception>
    /// <exception cref="ArgumentException">No enum value has the requested description.</exception>
    public static TEnum FromDescription<TEnum>(this string value) where TEnum : struct, Enum
    {
        ThrowHelper.ThrowIfNull(value, nameof(value));

        foreach (var member in (TEnum[])Enum.GetValues(typeof(TEnum)))
        {
            if (string.Equals(member.ToDescription(), value, StringComparison.InvariantCultureIgnoreCase))
            {
                return member;
            }
        }

        throw ThrowHelper.Argument($"Requested value '{value}' was not found.", nameof(value));
    }

    /// <summary>
    /// Converts a list of string enum flags to a single enum value. Names that are not valid members of <typeparamref name="T"/> are ignored.
    /// The input list is not modified.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="enumFlagsAsList">The list of string enum flags.</param>
    /// <returns>The combined enum value, or the zero value if no valid flags are found.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="enumFlagsAsList"/> is null.</exception>
    public static T ToEnumFlags<T>(this List<string> enumFlagsAsList) where T : struct, Enum
    {
        ThrowHelper.ThrowIfNull(enumFlagsAsList, nameof(enumFlagsAsList));

        var validNames = enumFlagsAsList.Where(c => Enum.TryParse<T>(c, true, out _));
        return Enum.TryParse<T>(string.Join(",", validNames), true, out var flags) ? flags : default;
    }

    /// <summary>
    /// Converts an enumerable collection of enum flags to a single enum value.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="enumFlagsAsList">The enumerable of enum flags.</param>
    /// <returns>The combined enum value.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="enumFlagsAsList"/> is null.</exception>
    public static T ToEnumFlags<T>(this IEnumerable<T> enumFlagsAsList) where T : struct, Enum
    {
        ThrowHelper.ThrowIfNull(enumFlagsAsList, nameof(enumFlagsAsList));

        return (T)Enum.Parse(typeof(T), string.Join(",", enumFlagsAsList));
    }

    /// <summary>
    /// Converts a string value to an enumeration of the specified type.
    /// </summary>
    /// <typeparam name="T">The enumeration type.</typeparam>
    /// <param name="value">The string value to convert.</param>
    /// <param name="defaultEnum">The value to return if the conversion fails.</param>
    /// <param name="ignoreCase">A flag indicating whether to ignore case during conversion.</param>
    /// <returns>The converted enumeration value or the default value if conversion fails.</returns>
    public static T ToEnum<T>(this string value, T defaultEnum, bool ignoreCase = true) where T : struct, Enum
    {
        return Enum.TryParse<T>(value, ignoreCase, out var result) ? result : defaultEnum;
    }

    /// <summary>
    /// Converts a string value to an enumeration of the specified type.
    /// </summary>
    /// <typeparam name="T">The enumeration type.</typeparam>
    /// <param name="value">The string value to convert.</param>
    /// <param name="ignoreCase">A flag indicating whether to ignore case during conversion.</param>
    /// <returns>The converted enumeration value.</returns>
    /// <exception cref="ArgumentException">The value is not a valid member of <typeparamref name="T"/>.</exception>
    public static T ToEnum<T>(this string value, bool ignoreCase = true) where T : struct, Enum
    {
        return (T)Enum.Parse(typeof(T), value, ignoreCase);
    }

    /// <summary>
    /// Gets an attribute on an enum field value.
    /// </summary>
    /// <typeparam name="T">The type of the attribute you want to retrieve.</typeparam>
    /// <param name="value">The enum value.</param>
    /// <returns>The attribute of type T that exists on the enum value, or null if not found.</returns>
    /// <example><![CDATA[string desc = myEnumVariable.GetAttributeOfType<DescriptionAttribute>().Description;]]></example>
    public static T? GetAttributeOfType<T>(this Enum value) where T : Attribute
    {
        ThrowHelper.ThrowIfNull(value, nameof(value));

        var field = value.GetType().GetField(value.ToString());
        var attributes = field?.GetCustomAttributes(typeof(T), false);
        return (attributes is { Length: > 0 }) ? (T)attributes[0] : null;
    }

    /// <summary>
    /// Gets an attribute on an enum field value.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <typeparam name="T">The type of the attribute you want to retrieve.</typeparam>
    /// <param name="value">The enum value.</param>
    /// <returns>The last attribute of type T that exists on the enum value, or null if not found.</returns>
    public static T? GetAttributeOfType<TEnum, T>(this TEnum value)
        where TEnum : struct, Enum
        where T : Attribute
    {
        return value.GetAttributeOfType<T>();
    }

    /// <summary>
    /// Determines if more than one flag is set within the provided enum value.
    /// </summary>
    /// <typeparam name="TValue">The enum type to check.</typeparam>
    /// <param name="flags">The enum value that contains the flags to evaluate.</param>
    /// <returns><c>true</c> if more than one flag is set; otherwise, <c>false</c>.</returns>
    public static bool HasMultipleFlags<TValue>(this TValue flags) where TValue : Enum
    {
        var bits = Convert.ToInt64(flags);
        return (bits & (bits - 1)) != 0;
    }

    /// <summary>
    /// Retrieves the display name for a specified enum value,
    /// using the <see cref="DisplayAttribute"/> if it exists.
    /// If there is no associated <c>DisplayAttribute</c>, the method returns the enum value converted to a spaced title case string.
    /// </summary>
    /// <typeparam name="TEnum">The enumeration type.</typeparam>
    /// <param name="value">The enum value.</param>
    /// <returns>The display name, or a spaced title case form of the enum name.</returns>
    public static string GetDisplayName<TEnum>(this TEnum value) where TEnum : struct, Enum
    {
        var attr = value.GetAttributeOfType<DisplayAttribute>();
        return attr?.GetName() ?? value.ToString().ToSpacedTitleCase();
    }

    /// <summary>
    /// Converts the provided enum value to its string representation.
    /// Uses the description attribute if present; otherwise falls back to the default string.
    /// </summary>
    /// <param name="type">The enum value to format.</param>
    /// <returns>The formatted string description of the enum, or an empty string if <paramref name="type"/> is null.</returns>
    public static string EnumToString(this Enum type)
    {
        if (type == null) return string.Empty;

        var description = type.GetDescription();
        return string.IsNullOrWhiteSpace(description) ? type.ToString() : description;
    }

    /// <summary>
    /// Combines primary and secondary enum values into a single formatted string representation.
    /// </summary>
    /// <param name="primaryType">The primary enum value or object.</param>
    /// <param name="subType">The secondary enum value or object.</param>
    /// <param name="separator">The delimiter used to separate the primary and secondary values (default is ": ").</param>
    /// <returns>A formatted string representing both values.</returns>
    public static string EnumToString(object? primaryType, object? subType, string separator = ": ")
    {
        var primaryDesc = (primaryType as Enum)?.GetDescription() ?? primaryType?.ToString();
        var subDesc = (subType as Enum)?.GetDescription() ?? subType?.ToString();

        return $"{primaryDesc}{separator}{subDesc}";
    }
    #endregion
}
