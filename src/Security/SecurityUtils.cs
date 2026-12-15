using System.Security.Cryptography;

namespace SilverBullet.Extras;

/// <summary>
/// Provides security-related utility methods for cryptographic operations.
/// </summary>
public static class SecurityUtils
{
    #region Methods
    /// <summary>
    /// Clears the contents of the specified array by filling it with zeros.
    /// </summary>
    /// <param name="array">The array to be cleared.</param>
    /// <remarks>
    /// This method should be used to ensure sensitive data (e.g., cryptographic keys)
    /// are cleared from memory to reduce the risk of exposure.
    /// </remarks>
    public static void Clear(Array array)
    {
        if (array != null)
        {
            Array.Clear(array, 0, array.Length);
        }
    }

    /// <summary>
    /// Generates a byte array filled with cryptographically strong random bytes.
    /// </summary>
    /// <param name="count">The number of bytes to generate. Must be a positive number.</param>
    /// <returns>A byte array containing <paramref name="count"/> random bytes.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="count"/> is less than or equal to zero.</exception>
    public static byte[] GenerateRandomBytes(int count)
    {
        ThrowHelper.ThrowIfOutOfRange(count, 0, int.MaxValue, paramName: nameof(count));

        byte[] bytes;
        using (var rng = RandomNumberGenerator.Create())
        {
            bytes = new byte[count];
            rng.GetBytes(bytes);
        }
        return bytes;
    }

    /// <summary>
    /// Generates a random byte array of 256 bits (32 bytes) using a cryptographically secure random number generator.
    /// This is used to provide cryptographic entropy for salting and IV generation during encryption processes.
    /// </summary>
    /// <returns>A byte array containing securely generated random bytes.</returns>
    public static byte[] Generate256BitsOfRandomEntropy()
    {
        var randomBytes = new byte[32]; // 32 Bytes will give us 256 bits.
        RandomNumberGenerator.Fill(randomBytes);
        return randomBytes;
    }
    #endregion
}
