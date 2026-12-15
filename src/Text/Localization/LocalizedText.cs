using System.Globalization;

namespace SilverBullet.Extras;

/// <summary>A literal or a resource key resolved on demand, independent of any UI framework.</summary>
/// <remarks>Identity is structural; comparing to a string instead compares the current display value.</remarks>
public readonly struct LocalizedText : IEquatable<LocalizedText>, IEquatable<string>
{
    #region Constructor
    private LocalizedText(string? value, bool isResourceKey, string? fallback)
    {
        _value = value;
        IsResourceKey = isResourceKey;
        _fallback = fallback;
    }
    #endregion

    #region Fields
    private readonly string? _value;
    private readonly string? _fallback;
    private static volatile Func<string, string, string?>? _resourceResolver;
    #endregion

    #region Properties
    /// <summary>The empty literal, equivalent to the default struct value.</summary>
    public static LocalizedText Empty => default;

    /// <summary>The original literal or lookup key, never null.</summary>
    public string KeyOrText => _value ?? string.Empty;

    /// <summary>Whether the stored value represents a resource key.</summary>
    public bool IsResourceKey { get; }

    /// <summary>Substitute for an empty key or a missing translation.</summary>
    public string Fallback => _fallback ?? string.Empty;

    /// <summary>Whether the key or literal is empty, regardless of fallback.</summary>
    public bool IsEmpty => KeyOrText.Length == 0;
    #endregion

    #region Methods
    /// <summary>Creates a literal; null means empty.</summary>
    public static LocalizedText Raw(string? text) => new(text, false, null);

    /// <summary>Creates a resource reference with an empty fallback.</summary>
    public static LocalizedText FromResource(string? resourceKey) => FromResource(resourceKey, null);

    /// <summary>Creates a resource reference with a fallback.</summary>
    public static LocalizedText FromResource(string? resourceKey, string? fallback) => new(resourceKey, true, fallback);

    /// <summary>Installs the application-wide resolver receiving the key and fallback. Replaces any previous resolver.</summary>
    public static void RegisterResolver(Func<string, string, string?> resolver) =>
        _resourceResolver = resolver ?? throw new ArgumentNullException(nameof(resolver));

    /// <summary>Removes the application-wide resolver.</summary>
    public static void ResetResolver() => _resourceResolver = null;

    /// <summary>Resolves using the application-wide resolver. Resolver errors propagate.</summary>
    /// <exception cref="InvalidOperationException">A nonempty key requires a registered resolver.</exception>
    public string Resolve()
    {
        if (!IsResourceKey || IsEmpty) return IsEmpty ? Fallback : KeyOrText;
        var resolver = _resourceResolver ?? throw new InvalidOperationException(
            $"Cannot resolve '{KeyOrText}'. Call LocalizedText.RegisterResolver at startup or pass a resolver to Resolve.");
        return Resolve(resolver);
    }

    /// <summary>Resolves with an isolated resolver, bypassing global state. Null or blank translations use the fallback.</summary>
    public string Resolve(Func<string, string, string?> resolver)
    {
        ThrowHelper.ThrowIfNull(resolver);
        if (IsEmpty) return Fallback;
        if (!IsResourceKey) return KeyOrText;
        string? translation = resolver(KeyOrText, Fallback);
        return string.IsNullOrWhiteSpace(translation) ? Fallback : translation;
    }

    /// <summary>For display and logging. A missing or throwing resolver uses the fallback, or the key if none was supplied.</summary>
    public string TrySafeResolve()
    {
        if (IsEmpty) return Fallback;
        if (!IsResourceKey) return KeyOrText;
        var resolver = _resourceResolver;
        if (resolver != null)
        {
            try { return Resolve(resolver); }
            catch (Exception ex) when (ex is not OutOfMemoryException)
            {
                // Display, logging and string comparisons must tolerate a broken resource provider.
            }
        }
        return Fallback.Length == 0 ? KeyOrText : Fallback;
    }

    /// <summary>Formats the strictly resolved text in the current culture. Invalid formats retain the template.</summary>
    public string WithArgs(params object?[]? args) => Format(CultureInfo.CurrentCulture, args);

    /// <summary>Formats the strictly resolved text using the given provider, or current culture when null.</summary>
    public string Format(IFormatProvider? provider, params object?[]? args)
    {
        string template = Resolve();
        if (args is null || args.Length == 0 || template.Length == 0) return template;
        try { return string.Format(provider, template, args); }
        catch (FormatException) { return template; }
    }

    /// <inheritdoc />
    public override string ToString() => TrySafeResolve();

    /// <summary>Compares the key, kind and fallback without resolving.</summary>
    public bool Equals(LocalizedText other) => IsResourceKey == other.IsResourceKey &&
        KeyOrText == other.KeyOrText && Fallback == other.Fallback;

    /// <summary>Compares the current safe display value to a string using ordinal equality.</summary>
    public bool Equals(string? other) => other != null && TrySafeResolve() == other;

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is LocalizedText other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(KeyOrText, IsResourceKey, Fallback);

    /// <summary>Converts a string to a literal.</summary>
    public static implicit operator LocalizedText(string? rawText) => Raw(rawText);

    /// <summary>Resolves strictly.</summary>
    public static explicit operator string(LocalizedText localizedText) => localizedText.Resolve();

    /// <summary>Compares structural identity.</summary>
    public static bool operator ==(LocalizedText left, LocalizedText right) => left.Equals(right);

    /// <summary>Compares structural inequality.</summary>
    public static bool operator !=(LocalizedText left, LocalizedText right) => !left.Equals(right);

    /// <summary>Compares display text.</summary>
    public static bool operator ==(LocalizedText left, string? right) => left.Equals(right);

    /// <summary>Compares display text for inequality.</summary>
    public static bool operator !=(LocalizedText left, string? right) => !left.Equals(right);

    /// <summary>Compares display text.</summary>
    public static bool operator ==(string? left, LocalizedText right) => right.Equals(left);

    /// <summary>Compares display text for inequality.</summary>
    public static bool operator !=(string? left, LocalizedText right) => !right.Equals(left);
    #endregion
}
