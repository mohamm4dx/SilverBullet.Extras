using Microsoft.Win32.SafeHandles;

namespace SilverBullet.Extras;

/// <summary>
/// Wraps a Windows module handle returned by <c>LoadLibrary</c>.
/// Calls <c>FreeLibrary</c> on disposal or finalization.
/// </summary>
public sealed class SafeWin32LibraryHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    #region Constructor
    private SafeWin32LibraryHandle() : base(true) { }
    #endregion

    #region Methods
    /// <summary>
    /// Releases the module handle.
    /// </summary>
    /// <returns><see langword="true"/> when <c>FreeLibrary</c> succeeds; otherwise, <see langword="false"/>.</returns>
    protected override bool ReleaseHandle()
    {
        // The parameterless constructor may be private: the marshaller creates instances via reflection.
        return NativeMethods.Windows.FreeLibrary(handle);
    }
    #endregion
}
