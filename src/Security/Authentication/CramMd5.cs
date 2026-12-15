using System.Security.Cryptography;
using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Implements the CRAM-MD5 algorithm as specified in <a href="http://tools.ietf.org/html/rfc2195">RFC 2195</a>.
/// </summary>
public static class CramMd5
{
    #region Constructor
    /// <summary>
    /// Initializes the static fields.
    /// </summary>
    static CramMd5()
    {
        ipad = new byte[BlockSize];
        opad = new byte[BlockSize];
        for (var i = 0; i < BlockSize; i++)
        {
            ipad[i] = 0x36;
            opad[i] = 0x5C;
        }
    }
    #endregion

    #region Constants
    /// <summary>
    /// The HMAC block size in bytes, as defined by RFC 2104.
    /// </summary>
    private const int BlockSize = 64;
    #endregion

    #region Fields
    /// <summary>
    /// The inner pad (RFC 2104): <see cref="BlockSize"/> bytes, each set to 0x36.
    /// </summary>
    private static readonly byte[] ipad;

    /// <summary>
    /// The outer pad (RFC 2104): <see cref="BlockSize"/> bytes, each set to 0x5C.
    /// </summary>
    private static readonly byte[] opad;
    #endregion

    #region Methods
    /// <summary>
    /// Computes the digest needed to login to a server using CRAM-MD5.<br/>
    /// <br/>
    /// This computes:<br/>
    /// MD5((password XOR opad), MD5((password XOR ipad), challenge))
    /// </summary>
    /// <param name="username">The username of the user who wants to log in.</param>
    /// <param name="password">The password for the <paramref name="username"/>.</param>
    /// <param name="challenge">
    /// The challenge received from the server when telling it CRAM-MD5 authenticated is wanted.
    /// Is a base64 encoded string.
    /// </param>
    /// <returns>The response to the challenge, which the server can validate and log in the user if correct.</returns>
    /// <exception cref="ArgumentNullException">
    /// If <paramref name="username"/>, <paramref name="password"/> or <paramref name="challenge"/> is <see langword="null"/>.
    /// </exception>
    /// <exception cref="FormatException">If <paramref name="challenge"/> is not a valid base64 string.</exception>
    public static string ComputeDigest(string username, string password, string challenge)
    {
        ThrowHelper.ThrowIfNull(username, nameof(username));
        ThrowHelper.ThrowIfNull(password, nameof(password));
        ThrowHelper.ThrowIfNull(challenge, nameof(challenge));

        // Get the password bytes
        var passwordBytes = GetSharedSecretInBytes(password);

        // The challenge is encoded in base64
        var challengeBytes = Convert.FromBase64String(challenge);

        // Now XOR the password with the opad and ipad magic bytes
        var passwordOpad = Xor(passwordBytes, opad);
        var passwordIpad = Xor(passwordBytes, ipad);

        // Now do the computation: MD5((password XOR opad), MD5((password XOR ipad), challenge))
        var digestValue = Hash(Concatenate(passwordOpad, Hash(Concatenate(passwordIpad, challengeBytes))));

        // Convert the bytes to a hex string
        var hex = digestValue.ToHex();

        // Include the username in the resulting base64 encoded response
        return Convert.ToBase64String(Encoding.ASCII.GetBytes(username + " " + hex));
    }

    /// <summary>
    /// Hashes a byte array using the <see cref="MD5"/> algorithm.
    /// </summary>
    private static byte[] Hash(byte[] toHash)
    {
        ThrowHelper.ThrowIfNull(toHash, nameof(toHash));

        using var md5 = MD5.Create();
        return md5.ComputeHash(toHash);
    }

    /// <summary>
    /// Concatenates two byte arrays into one.
    /// </summary>
    private static byte[] Concatenate(byte[] one, byte[] two)
    {
        ThrowHelper.ThrowIfNull(one, nameof(one));
        ThrowHelper.ThrowIfNull(two, nameof(two));

        // Create space for both byte arrays in one
        var concatenated = new byte[one.Length + two.Length];

        // Copy the first one over
        Buffer.BlockCopy(one, 0, concatenated, 0, one.Length);

        // Copy the second one over
        Buffer.BlockCopy(two, 0, concatenated, one.Length, two.Length);

        return concatenated;
    }

    /// <summary>
    /// XORs a byte array with another.
    /// </summary>
    private static byte[] Xor(byte[] toXor, byte[] toXorWith)
    {
        ThrowHelper.ThrowIfNull(toXor, nameof(toXor));
        ThrowHelper.ThrowIfNull(toXorWith, nameof(toXorWith));
        ThrowHelper.ThrowIfInvalidArgument(toXor.Length != toXorWith.Length, "The lengths of the arrays must be equal");

        var xored = new byte[toXor.Length];

        // XOR each individual byte.
        for (var i = 0; i < toXor.Length; i++)
        {
            xored[i] = (byte)(toXor[i] ^ toXorWith[i]);
        }

        return xored;
    }

    /// <summary>
    /// Gets the shared secret in bytes, normalized to <see cref="BlockSize"/> bytes as RFC 2104 requires.
    /// </summary>
    private static byte[] GetSharedSecretInBytes(string password)
    {
        ThrowHelper.ThrowIfNull(password, nameof(password));

        // Get the password in bytes
        var passwordBytes = Encoding.ASCII.GetBytes(password);

        // Keys longer than the block size are hashed first
        if (passwordBytes.Length > BlockSize)
        {
            passwordBytes = Hash(passwordBytes);
        }

        // Keys shorter than the block size are zero-padded on the right
        if (passwordBytes.Length != BlockSize)
        {
            var returner = new byte[BlockSize];
            Buffer.BlockCopy(passwordBytes, 0, returner, 0, passwordBytes.Length);
            return returner;
        }

        return passwordBytes;
    }
    #endregion
}
