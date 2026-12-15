using System.Security.Cryptography;
using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Computes the Message Digest 5 (<see cref="MD5"/>) hash for the APOP (Authentication Protocol) command
/// in POP3 (Post Office Protocol version 3) to securely authenticate a user.
/// </summary>
public static class Apop
{
    #region Methods
    /// <summary>
    /// Computes the digest for the APOP command, allowing the server to verify the user's password
    /// without transmitting it in clear text.
    /// </summary>
    /// <param name="password">The user's password.</param>
    /// <param name="serverTimestamp">The timestamp advertised in the server's POP3 greeting.</param>
    /// <returns>The MD5 hash of the concatenation of the server timestamp and password, represented as a lowercase hexadecimal string.</returns>
    /// <exception cref="ArgumentNullException">Thrown if either <paramref name="password"/> or <paramref name="serverTimestamp"/> is null.</exception>
    public static string ComputeDigest(string password, string serverTimestamp)
    {
        ThrowHelper.ThrowIfNull(password, nameof(password));
        ThrowHelper.ThrowIfNull(serverTimestamp, nameof(serverTimestamp));

        var digestToHash = Encoding.ASCII.GetBytes(serverTimestamp + password);

        using var md5 = MD5.Create();
        var hashBytes = md5.ComputeHash(digestToHash);
        return hashBytes.ToHex();
    }
    #endregion
}
