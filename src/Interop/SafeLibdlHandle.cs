using Microsoft.Win32.SafeHandles;

namespace SilverBullet.Extras;

/// <summary>
/// Wraps a Unix shared-object handle returned by <c>dlopen</c>.
/// Calls <c>dlclose</c> on disposal or finalization.
/// </summary>
public sealed class SafeLibdlHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    #region Constructor
    private SafeLibdlHandle() : base(true) { }
    #endregion

    #region Methods
    /// <summary>
    /// Releases the shared-object handle.
    /// </summary>
    /// <returns><see langword="true"/> when <c>dlclose</c> succeeds; otherwise, <see langword="false"/>.</returns>
    protected override bool ReleaseHandle()
    {
        // Finalizer-safe: runs even if the owning code never disposed the handle.
        return NativeMethods.Unix.dlclose(handle) == 0;
    }
    #endregion
}
