namespace SilverBullet.Extras;

/// <summary>
/// Defines commonly used character sets for string generation and validation tasks.
/// All members are compile-time constants, so consuming assemblies must be recompiled if any value changes.
/// </summary>
public static class StringConstants
{
    #region Constants
    // --- Base Character Sets ---

    /// <summary>
    /// Lowercase English alphabet characters: a-z.
    /// </summary>
    public const string Lowercase = "abcdefghijklmnopqrstuvwxyz";

    /// <summary>
    /// Uppercase English alphabet characters: A-Z.
    /// </summary>
    public const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

    /// <summary>
    /// Decimal digits: 0-9.
    /// </summary>
    public const string Digits = "0123456789";

    /// <summary>
    /// A set of special characters for passwords or identifiers.
    /// It includes the non-ASCII character '£' and characters such as backslash, quotes and '-', which may need escaping in JSON, SQL, command lines and regular expressions.
    /// </summary>
    public const string Symbols = "\\!\"£$%&/()=?^'{}[]@#,;.:-_*+";

    /// <summary>
    /// Lowercase hexadecimal characters: 0-9 and a-f.
    /// </summary>
    public const string Hexadecimal = Digits + "abcdef";

    // --- Combined Character Sets ---

    /// <summary>
    /// Uppercase letters combined with digits.
    /// </summary>
    public const string UpperCaseAndDigits = Uppercase + Digits;

    /// <summary>
    /// Lowercase letters combined with digits.
    /// </summary>
    public const string LowerCaseAndDigits = Lowercase + Digits;

    /// <summary>
    /// Lowercase and uppercase letters combined.
    /// </summary>
    public const string LettersOnly = Lowercase + Uppercase;

    /// <summary>
    /// Lowercase letters, uppercase letters and digits combined.
    /// </summary>
    public const string Alphanumeric = LettersOnly + Digits;

    /// <summary>
    /// Letters, digits and symbols combined.
    /// </summary>
    public const string AllCharacters = Alphanumeric + Symbols;
    #endregion
}
