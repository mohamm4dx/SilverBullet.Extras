using System.Security.Cryptography;
using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// A deterministic <see cref="RandomNumberGenerator"/> that emits the UTF-8 bytes of a fixed salt instead of random data.
/// It is not cryptographically secure and must never be used to generate secrets.
/// </summary>
/// <remarks>
/// A buffer shorter than the salt receives a truncated salt; a longer buffer keeps its remaining bytes unchanged.
/// </remarks>
public sealed class FakeRNG : RandomNumberGenerator
{
    #region Constructor
    /// <summary>
    /// Initializes a new instance of the <see cref="FakeRNG"/> class.
    /// </summary>
    /// <param name="salt">The salt whose UTF-8 bytes are emitted.</param>
    /// <exception cref="ArgumentNullException"><paramref name="salt"/> is null.</exception>
    public FakeRNG(string salt)
    {
        ThrowHelper.ThrowIfNull(salt);
        _salt = Encoding.UTF8.GetBytes(salt);
    }
    #endregion

    #region Fields
    private readonly byte[] _salt;
    #endregion

    #region Methods
    /// <inheritdoc/>
    public override void GetBytes(byte[] data)
    {
        ThrowHelper.ThrowIfNull(data);
        GetBytes(data.AsSpan());
    }

    /// <inheritdoc/>
    public override void GetBytes(Span<byte> data)
    {
        _salt.AsSpan(0, Math.Min(_salt.Length, data.Length)).CopyTo(data);
    }
    #endregion
}
