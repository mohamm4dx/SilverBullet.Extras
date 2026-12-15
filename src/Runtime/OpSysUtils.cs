using System.Runtime.InteropServices;

namespace SilverBullet.Extras;

/// <summary>
/// Helper class for determining the operating system platform.
/// </summary>
public static class OpSysUtils
{
    #region Methods
    /// <summary>
    /// Gets the current operating system platform.
    /// </summary>
    /// <returns>
    /// One of the following values:
    /// <list type="bullet">
    /// <item><description><see cref="OSPlatform.OSX"/></description></item>
    /// <item><description><see cref="OSPlatform.Linux"/></description></item>
    /// <item><description><see cref="OSPlatform.Windows"/></description></item>
    /// <item><description>OSPlatform.Create("Unknown")</description></item>
    /// </list>
    /// </returns>
    public static OSPlatform GetCurrentOSPlatform()
    {
        // Check if the current operating system is macOS
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            return OSPlatform.OSX;
        }
        // Check if the current operating system is Linux
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            return OSPlatform.Linux;
        }
        // Check if the current operating system is Windows
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            return OSPlatform.Windows;
        }
        // If none of the above checks pass, return an unknown platform
        return OSPlatform.Create("Unknown");
    }

    /// <summary>
    /// Checks if the current operating system is Windows.
    /// </summary>
    /// <returns>True if the current operating system is Windows, false otherwise.</returns>
    public static bool IsWindows() => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

    /// <summary>
    /// Checks if the current operating system is Linux.
    /// </summary>
    /// <returns>True if the current operating system is Linux, false otherwise.</returns>
    public static bool IsLinux() => RuntimeInformation.IsOSPlatform(OSPlatform.Linux);

    /// <summary>
    /// Checks if the current operating system is macOS.
    /// </summary>
    /// <returns>True if the current operating system is macOS, false otherwise.</returns>
    public static bool IsMacOS() => RuntimeInformation.IsOSPlatform(OSPlatform.OSX);

    /// <summary>
    /// Gets the operating system architecture.
    /// </summary>
    /// <returns>The operating system architecture.</returns>
    public static Architecture GetOperatingSystemArchitecture() => RuntimeInformation.OSArchitecture;

    /// <summary>
    /// Checks if the current operating system is 64-bit.
    /// </summary>
    /// <returns>True if the current operating system is 64-bit, false otherwise.</returns>
    public static bool Is64Bit() => RuntimeInformation.OSArchitecture == Architecture.X64 || RuntimeInformation.OSArchitecture == Architecture.Arm64;
    #endregion
}
