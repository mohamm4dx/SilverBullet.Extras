using System.ComponentModel;

namespace SilverBullet.Extras;

/// <summary>A single transformation. Numeric values are stable for persisted configuration.</summary>
public enum StringTransformation
{
    #region Values
    /// <summary>Leaves the input unchanged.</summary>
    [Description("Default")]
    Default = 0,

    /// <summary>Uses invariant lowercase.</summary>
    [Description("Lowercase")]
    Lowercase = 1,

    /// <summary>Uses invariant uppercase.</summary>
    [Description("Uppercase")]
    Uppercase = 2,

    /// <summary>Escapes a URI component, not a full URL.</summary>
    [Description("URL Encode")]
    UrlEncode = 3,

    /// <summary>Unescapes a URI component without replacing plus signs.</summary>
    [Description("URL Decode")]
    UrlDecode = 4,

    /// <summary>Removes surrounding whitespace.</summary>
    [Description("Trim")]
    Trim = 5,

    /// <summary>Encodes HTML text.</summary>
    [Description("HTML Encode")]
    HtmlEncode = 6,

    /// <summary>Decodes HTML entities.</summary>
    [Description("HTML Decode")]
    HtmlDecode = 7,

    /// <summary>Converts Persian and Arabic-Indic digits to ASCII.</summary>
    [Description("ASCII Digits")]
    AsciiDigits = 8,

    /// <summary>Converts ASCII and Arabic-Indic digits to Persian.</summary>
    [Description("Persian Digits")]
    PersianDigits = 9,

    /// <summary>Applies Unicode normalization form C.</summary>
    [Description("Normalize Unicode (NFC)")]
    NormalizeUnicode = 10,
    #endregion
}
