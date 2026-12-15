namespace SilverBullet.Extras;

/// <summary>
/// Defines the contract for converting numeric values into their word representation.
/// Implement this interface to add support for new languages.
/// </summary>
public interface INumberToWordsConverter
{
    #region Methods
    /// <summary>
    /// Converts a signed 64-bit integer into its word representation.
    /// </summary>
    /// <param name="number">The number to convert.</param>
    /// <returns>The word representation of the number.</returns>
    string Convert(long number);
    #endregion
}
