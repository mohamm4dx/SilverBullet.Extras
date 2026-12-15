using System.Security.Cryptography;

namespace SilverBullet.Extras;

/// <summary>
/// Provides a thread-local <see cref="Random"/> instance for each thread.
/// Each instance is seeded with a cryptographically secure value, which avoids lock contention
/// and the shared state of a single <see cref="Random"/> instance across threads.
/// </summary>
/// <remarks>
/// If you target .NET 6 or later, use the built-in <c>Random.Shared</c> instead of this class.
/// </remarks>
public static class Randomizer
{
    #region Fields
    [ThreadStatic]
    private static Random? _rand;
    #endregion

    #region Properties
    /// <summary>
    /// Gets the <see cref="Random"/> instance for the current thread.
    /// The instance is created on first access by each thread.
    /// </summary>
    public static Random Instance => _rand ??= Generate();
    #endregion

    #region Methods
    /// <summary>
    /// Creates a new <see cref="Random"/> instance seeded with a cryptographically secure random integer.
    /// </summary>
    /// <returns>A securely seeded <see cref="Random"/> instance.</returns>
    private static Random Generate()
    {
        byte[] buffer = new byte[4];
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(buffer);
        }
        return new Random(BitConverter.ToInt32(buffer, 0));
    }
    #endregion
}
