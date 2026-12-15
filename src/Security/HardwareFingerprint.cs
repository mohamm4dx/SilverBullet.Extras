using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace SilverBullet.Extras;

/// <summary>
/// Provides a static method that returns a Base64-encoded SHA256 hash of hardware identifiers
/// for Windows, Linux, and macOS, with a fallback based on machine properties.
/// The result is cached after the first call.
/// </summary>
public static class HardwareFingerprint
{
    #region Constants
    /// <summary>
    /// Maximum time in milliseconds to wait for an external command to finish.
    /// </summary>
    private const int CommandTimeoutMs = 3000;
    #endregion

    #region Fields
    /// <summary>
    /// Caches the generated hardware fingerprint. Populated on the first successful call to GetHardwareId().
    /// </summary>
    private static string _fingerprint = string.Empty;

    /// <summary>
    /// Guards the generation and assignment of the cached fingerprint.
    /// </summary>
    private static readonly object _syncRoot = new object();
    #endregion

    #region Methods
    /// <summary>
    /// Generates and returns a hardware identifier for the current machine.
    /// The method detects the operating system through <see cref="OpSysUtils.GetCurrentOSPlatform"/>
    /// and uses platform-specific commands to retrieve hardware identifiers.
    /// The resulting string is hashed using SHA256 and encoded in Base64.
    /// </summary>
    /// <returns>
    /// A Base64 encoded string representing the SHA256 hash of the machine's hardware ID.
    /// Returns a cached value after the first call.
    /// </returns>
    public static string GetHardwareId()
    {
        lock (_syncRoot)
        {
            // Return the cached fingerprint if it has already been generated.
            if (!string.IsNullOrEmpty(_fingerprint))
            {
                return _fingerprint;
            }

            string rawId;

            try
            {
                OSPlatform platform = OpSysUtils.GetCurrentOSPlatform();

                if (platform == OSPlatform.Windows)
                {
                    rawId = GetWindowsHardwareId();
                }
                else if (platform == OSPlatform.Linux)
                {
                    rawId = GetLinuxHardwareId();
                }
                else if (platform == OSPlatform.OSX)
                {
                    rawId = GetMacHardwareId();
                }
                else
                {
                    // The OS is not supported, so use the generic fallback ID.
                    rawId = GetFallbackId();
                }
            }
            catch (Exception)
            {
                // Any platform-specific failure uses the fallback ID.
                rawId = GetFallbackId();
            }

            // Ensure that the raw ID is not null or empty before hashing.
            if (string.IsNullOrWhiteSpace(rawId))
            {
                rawId = GetFallbackId();
            }

            // Hash the raw identifier to create a fixed-length value.
            using (var sha256 = SHA256.Create())
            {
                byte[] hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawId));
                _fingerprint = Convert.ToBase64String(hash);
            }

            return _fingerprint;
        }
    }

    // --- Platform-Specific ID Generation ---

    /// <summary>
    /// Retrieves hardware identifiers on Windows using PowerShell.
    /// It fetches the processor ID and the baseboard serial number.
    /// </summary>
    /// <returns>A concatenated string of the CPU ID and motherboard serial number.</returns>
    private static string GetWindowsHardwareId()
    {
        // -NoProfile skips loading the user profile, which speeds up the command.
        string cpuId = RunCommand("powershell", "-NoProfile -Command \"(Get-CimInstance Win32_Processor).ProcessorId\"");
        string boardSerial = RunCommand("powershell", "-NoProfile -Command \"(Get-CimInstance Win32_BaseBoard).SerialNumber\"");

        return CleanOutput(cpuId + boardSerial);
    }

    /// <summary>
    /// Retrieves a machine identifier on Linux.
    /// It prefers <c>/etc/machine-id</c>, then the DMI product UUID, then the hostname.
    /// </summary>
    /// <returns>A machine identifier string.</returns>
    private static string GetLinuxHardwareId()
    {
        if (File.Exists("/etc/machine-id"))
        {
            return File.ReadAllText("/etc/machine-id").Trim();
        }

        // The DMI product UUID may require elevated permissions to read.
        if (File.Exists("/sys/class/dmi/id/product_uuid"))
        {
            return File.ReadAllText("/sys/class/dmi/id/product_uuid").Trim();
        }

        return RunCommand("hostname", string.Empty);
    }

    /// <summary>
    /// Retrieves the hardware UUID (IOPlatformUUID) on macOS.
    /// </summary>
    /// <returns>The IOPlatformUUID string, or the hostname if it cannot be found.</returns>
    private static string GetMacHardwareId()
    {
        string output = RunCommand("ioreg", "-rd1 -c IOPlatformExpertDevice");
        var match = Regex.Match(output, "\"IOPlatformUUID\"\\s*=\\s*\"([^\"]+)\"");

        return match.Success ? match.Groups[1].Value : RunCommand("hostname", string.Empty);
    }

    /// <summary>
    /// Generates a fallback identifier from basic environment properties.
    /// It is used when the primary methods fail or the OS is not supported.
    /// </summary>
    /// <returns>A string combining the machine name, processor count, and OS version.</returns>
    private static string GetFallbackId()
    {
        return $"{Environment.MachineName}-{Environment.ProcessorCount}-{Environment.OSVersion}";
    }

    // --- Helpers ---

    /// <summary>
    /// Executes a command and captures its standard output, waiting at most <see cref="CommandTimeoutMs"/>.
    /// </summary>
    /// <param name="fileName">The command or executable to run (for example, "powershell" or "ioreg").</param>
    /// <param name="arguments">The arguments to pass to the command.</param>
    /// <returns>The standard output of the command, or an empty string if the command fails or times out.</returns>
    private static string RunCommand(string fileName, string arguments)
    {
        try
        {
            var processStartInfo = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8
            };

            using var process = Process.Start(processStartInfo);
            if (process == null)
            {
                return string.Empty;
            }

            // Read on a separate task so the timeout applies even if the command hangs.
            Task<string> readTask = process.StandardOutput.ReadToEndAsync();
            if (!readTask.Wait(CommandTimeoutMs))
            {
                TryKill(process);
                return string.Empty;
            }

            return readTask.Result;
        }
        catch (Exception ex) when (ex is Win32Exception || ex is InvalidOperationException || ex is IOException || ex is PlatformNotSupportedException || ex is AggregateException)
        {
            // The command is missing or cannot be started or read.
            return string.Empty;
        }
    }

    /// <summary>
    /// Stops a process that did not finish in time.
    /// </summary>
    /// <param name="process">The process to stop.</param>
    private static void TryKill(Process process)
    {
        try
        {
            process.Kill();
        }
        catch (Exception ex) when (ex is InvalidOperationException || ex is Win32Exception)
        {
            // The process already exited, so there is nothing left to stop.
        }
    }

    /// <summary>
    /// Removes all whitespace characters from raw command output.
    /// </summary>
    /// <param name="input">The string to clean.</param>
    /// <returns>The input with all whitespace removed, or an empty string if the input is null or whitespace.</returns>
    private static string CleanOutput(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return string.Empty;
        }

        return Regex.Replace(input, @"\s+", string.Empty);
    }
    #endregion
}
