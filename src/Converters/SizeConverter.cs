using System.Globalization;

namespace SilverBullet.Extras;

/// <summary>
/// Converts size strings such as "104 kB" to byte counts and formats byte counts as readable sizes.
/// Does not distinguish kilobits from kilobytes. Source of the approach: http://stackoverflow.com/a/7333402/477854
/// </summary>
public static class SizeConverter
{
    #region Constants
    private const int MaxDecimalPlaces = 14;
    #endregion

    #region Fields
    private static readonly Dictionary<string, long> UnitsToMultiplicator = new()
    {
        { "", 1L },
        { "B", 1L },
        { "KB", 1024L },
        { "MB", 1024L * 1024L },
        { "GB", 1024L * 1024L * 1024L },
        { "TB", 1024L * 1024L * 1024L * 1024L },
        { "PB", 1024L * 1024L * 1024L * 1024L * 1024L },
        { "EB", 1024L * 1024L * 1024L * 1024L * 1024L * 1024L },
    };

    private static readonly string[] SuffixesBitsBinary = ["bit", "Kibit", "Mibit", "Gibit", "Tibit", "Pibit", "Eibit"];
    private static readonly string[] SuffixesBitsDecimal = ["bit", "Kbit", "Mbit", "Gbit", "Tbit", "Pbit", "Ebit"];
    private static readonly string[] SuffixesBytesBinary = ["B", "KiB", "MiB", "GiB", "TiB", "PiB", "EiB"];
    private static readonly string[] SuffixesBytesDecimal = ["B", "KB", "MB", "GB", "TB", "PB", "EB"];
    #endregion

    #region Methods
    /// <summary>
    /// Parses a size with an optional unit, such as "104 kB", and returns its size in bytes.
    /// </summary>
    /// <param name="value">The size to parse, for example "104 kB".</param>
    /// <returns>The size in bytes, truncated toward zero.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="value"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">Thrown when the unit is unknown.</exception>
    /// <exception cref="FormatException">Thrown when the numeric part cannot be parsed.</exception>
    /// <exception cref="OverflowException">Thrown when the size does not fit in a <see cref="long"/>.</exception>
    public static long ToBytes(string value)
    {
        ThrowHelper.ThrowIfNull(value, nameof(value));

        string trimmed = value.Trim();
        string unit = ExtractUnit(trimmed);
        var number = trimmed.AsSpan(0, trimmed.Length - unit.Length).Trim();
        long multiplicator = MultiplicatorForUnit(unit);
        decimal size = decimal.Parse(number, NumberStyles.Number, CultureInfo.InvariantCulture);
        return checked((long)(multiplicator * size));
    }

    /// <summary>
    /// Formats a byte count as a human-readable size, such as "1.50 MB".
    /// </summary>
    /// <param name="byteCount">The number of bytes. Negative values are formatted with a leading minus sign.</param>
    /// <param name="outputBits">When <c>true</c>, outputs bits instead of bytes, for example "Gbit" instead of "GB".</param>
    /// <param name="binaryUnit">When <c>true</c>, uses powers of 1024 and binary prefixes, for example "GiB" and "Gibit".</param>
    /// <param name="decimalPlaces">The maximum number of decimal places, from 0 to 14.</param>
    /// <returns>The human-readable size string.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="decimalPlaces"/> is outside 0 to 14.</exception>
    public static string ToReadableSize(long byteCount, bool outputBits = false,
        bool binaryUnit = false, int decimalPlaces = 2)
    {
        ThrowHelper.ThrowIfOutOfRange(
            decimalPlaces < 0 || decimalPlaces > MaxDecimalPlaces,
            $"Parameter decimalPlaces must be between 0 and {MaxDecimalPlaces}.",
            nameof(decimalPlaces));

        string[] suffixes = outputBits
            ? (binaryUnit ? SuffixesBitsBinary : SuffixesBitsDecimal)
            : (binaryUnit ? SuffixesBytesBinary : SuffixesBytesDecimal);

        if (byteCount == 0)
        {
            return "0 " + suffixes[0];
        }

        double divisorBase = binaryUnit ? 1024.0 : 1000.0;

        // Math.Abs(long.MinValue) overflows, so the magnitude is held as a double.
        double magnitude = Math.Abs((double)byteCount);

        // Comparing against exact powers avoids the floating-point error in Math.Log for values such as 10^9.
        int place = 0;
        while (place < suffixes.Length - 1 && magnitude >= Math.Pow(divisorBase, place + 1))
        {
            place++;
        }

        double scaled = Math.Round(magnitude / Math.Pow(divisorBase, place), decimalPlaces + 1);

        // One byte is eight bits, so the bit output multiplies the scaled value by 8.
        double valueUnits = scaled * (outputBits ? 8.0 : 1.0);
        double signed = byteCount < 0 ? -valueUnits : valueUnits;

        string format = decimalPlaces == 0 ? "0" : "0." + new string('0', decimalPlaces);
        return signed.ToString(format, CultureInfo.InvariantCulture) + " " + suffixes[place];
    }

    /// <summary>
    /// Extracts the unit from the end of a size string, in uppercase.
    /// </summary>
    /// <param name="sizeWithUnit">The size string that ends with the unit.</param>
    /// <returns>The unit in uppercase, or an empty string when there is none.</returns>
    private static string ExtractUnit(string sizeWithUnit)
    {
        int start = sizeWithUnit.Length;

        while (start > 0 && sizeWithUnit[start - 1] != ' ' && !IsDigit(sizeWithUnit[start - 1]))
        {
            start--;
        }

        return sizeWithUnit[start..].ToUpperInvariant();
    }

    /// <summary>
    /// Determines whether a character is an ASCII digit from 0 to 9.
    /// </summary>
    /// <param name="value">The character to check.</param>
    /// <returns><c>true</c> if the character is a digit; otherwise, <c>false</c>.</returns>
    private static bool IsDigit(char value) => value >= '0' && value <= '9';

    /// <summary>
    /// Gets the byte multiplier for a unit.
    /// </summary>
    /// <param name="unit">The unit, case-insensitive.</param>
    /// <returns>The number of bytes in one of the unit.</returns>
    /// <exception cref="ArgumentException">Thrown when the unit is unknown.</exception>
    private static long MultiplicatorForUnit(string unit)
    {
        string key = unit.Length == 3 && unit.EndsWith("IB", StringComparison.Ordinal) ? unit.Remove(1, 1) : unit;
        if (UnitsToMultiplicator.TryGetValue(key, out long result)) return result;
        throw new ArgumentException($"Unknown unit: {unit}", nameof(unit));
    }
    #endregion
}
