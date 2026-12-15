namespace SilverBullet.Extras;

/// <summary>
/// Defines a strategy for converting word representations of numbers (e.g., "one hundred")
/// into their corresponding numeric values.
/// Implementations of this interface handle specific languages or formats.
/// </summary>
public interface IWordsToNumberConverter
{
    #region Methods
    /// <summary>
    /// Converts a string representation of a number to a long integer.
    /// </summary>
    /// <param name="words">The string containing the number (e.g. "one hundred").</param>
    /// <returns>The numeric value.</returns>
    long Convert(string words);
    #endregion
}
