using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods and utilities for <see cref="Process"/>,
/// allowing cross-platform execution of scripts, commands, and external applications.
/// </summary>
public static class ProcessUtils
{
    #region Methods
    // --- Script Execution ---

    /// <summary>
    /// Runs a script file and captures its standard output synchronously.
    /// </summary>
    /// <param name="path">The path to the script file.</param>
    /// <returns>The standard output of the script, or <see langword="null"/> if the script type is unsupported or the output is empty.</returns>
    /// <remarks>
    /// Supported script types: .bat, .ps1, .sh.
    /// </remarks>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null or white space.</exception>
    /// <exception cref="InvalidOperationException">The script process could not be started or read.</exception>
    public static string? RunScript(string path)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path, "The script path cannot be null or white space.", nameof(path));

        var startInfo = CreateScriptStartInfo(path);
        if (startInfo == null)
        {
            return null;
        }

        using var process = new Process { StartInfo = startInfo };

        try
        {
            process.Start();

            // ReadToEnd returns only after the output stream is closed, so the process is finishing.
            string output = process.StandardOutput.ReadToEnd();
            process.WaitForExit();
            return output.Length > 0 ? output : null;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to start script process.", ex);
        }
    }

    /// <summary>
    /// Runs a script file and captures its standard output asynchronously.
    /// </summary>
    /// <param name="path">The path to the script file.</param>
    /// <returns>A task returning the standard output of the script, or <see langword="null"/> if the script type is unsupported or the output is empty.</returns>
    /// <remarks>
    /// Supported script types: .bat, .ps1, .sh.
    /// </remarks>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null or white space. Thrown synchronously.</exception>
    /// <exception cref="InvalidOperationException">The script process could not be started. Stored in the returned task.</exception>
    public static Task<string?> RunScriptAsync(string path)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path, "The script path cannot be null or white space.", nameof(path));

        var startInfo = CreateScriptStartInfo(path);
        if (startInfo == null)
        {
            return Task.FromResult<string?>(null);
        }

        // Asynchronous continuations must not run inside the process event thread.
        var tcs = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        var stdOut = new StringBuilder();
        var process = new Process
        {
            EnableRaisingEvents = true,
            StartInfo = startInfo
        };

        process.OutputDataReceived += (_, args) =>
        {
            if (args.Data != null)
            {
                stdOut.AppendLine(args.Data);
            }
        };

        process.Exited += (_, _) =>
        {
            try
            {
                // Exited can fire before the last output event; the parameterless overload waits for the readers.
                process.WaitForExit();
                tcs.TrySetResult(stdOut.Length > 0 ? stdOut.ToString() : null);
            }
            catch (Exception ex)
            {
                tcs.TrySetException(ex);
            }
            finally
            {
                process.Dispose();
            }
        };

        try
        {
            process.Start();
            process.BeginOutputReadLine();
        }
        catch (Exception ex)
        {
            process.Dispose();
            tcs.TrySetException(new InvalidOperationException("Failed to start script process.", ex));
        }

        return tcs.Task;
    }

    // --- Command Execution ---

    /// <summary>
    /// Executes a command-line application synchronously and captures its standard output.
    /// </summary>
    /// <param name="fileName">The application or command to execute.</param>
    /// <param name="arguments">The arguments to pass to the application.</param>
    /// <returns>The standard output of the executed command. Standard error is discarded.</returns>
    /// <exception cref="ArgumentException"><paramref name="fileName"/> is null or white space.</exception>
    public static string ExecuteCommand(string fileName, string arguments = "")
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(fileName, "The file name cannot be null or white space.", nameof(fileName));

        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        using var process = new Process { StartInfo = startInfo };

        // Attached before Start so no early stderr line is lost; an undrained stderr pipe can block the child.
        process.ErrorDataReceived += (_, _) => { };

        process.Start();
        process.BeginErrorReadLine();

        string output = process.StandardOutput.ReadToEnd();
        process.WaitForExit();

        return output;
    }

    /// <summary>
    /// Executes a command-line application asynchronously and captures its standard output.
    /// </summary>
    /// <param name="fileName">The application or command to execute.</param>
    /// <param name="arguments">The arguments to pass to the application.</param>
    /// <param name="cancellationToken">A token that kills the process when cancelled.</param>
    /// <returns>A task returning the standard output of the executed command. Standard error is discarded.</returns>
    /// <exception cref="ArgumentException"><paramref name="fileName"/> is null or white space.</exception>
    /// <exception cref="OperationCanceledException">The operation was cancelled.</exception>
    public static async Task<string> ExecuteCommandAsync(string fileName, string arguments = "", CancellationToken cancellationToken = default)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(fileName, "The file name cannot be null or white space.", nameof(fileName));
        cancellationToken.ThrowIfCancellationRequested();

        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        using var process = new Process { StartInfo = startInfo, EnableRaisingEvents = true };
        var exitSource = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        process.Exited += (_, _) => exitSource.TrySetResult(true);

        // Declared after the process, so it is disposed first and never touches a disposed process.
        using var registration = cancellationToken.Register(() =>
        {
            exitSource.TrySetCanceled(cancellationToken);
            try
            {
                if (!process.HasExited)
                {
                    process.Kill();
                }
            }
            catch (InvalidOperationException)
            {
                // The process exited or was not started; nothing to kill.
            }
        });

        process.Start();

        var outputTask = process.StandardOutput.ReadToEndAsync();
        var errorTask = process.StandardError.ReadToEndAsync();

        await exitSource.Task.ConfigureAwait(false);
        await errorTask.ConfigureAwait(false);

        return await outputTask.ConfigureAwait(false);
    }

    // --- Cross-Platform Explorers and Browsers ---

    /// <summary>
    /// Saves the provided HTML content to a temporary file and opens it in the default web browser synchronously.
    /// </summary>
    /// <param name="htmlContent">The HTML content to display.</param>
    /// <param name="cacheFolderPath">Optional. The folder to save the HTML file in. Defaults to the system Temp folder.</param>
    /// <remarks>The file is not deleted afterwards because the browser may still be reading it.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="htmlContent"/> is <see langword="null"/>.</exception>
    public static void OpenHtmlInBrowser(string htmlContent, string? cacheFolderPath = null)
    {
        ThrowHelper.ThrowIfNull(htmlContent, nameof(htmlContent));

        var filePath = CreateHtmlFilePath(cacheFolderPath);
        File.WriteAllText(filePath, htmlContent, Encoding.UTF8);

        OpenUrlOrFileInDefaultApp(filePath);
    }

    /// <summary>
    /// Saves the provided HTML content to a temporary file and opens it in the default web browser asynchronously.
    /// </summary>
    /// <param name="htmlContent">The HTML content to display.</param>
    /// <param name="cacheFolderPath">Optional. The folder to save the HTML file in. Defaults to the system Temp folder.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>The file is not deleted afterwards because the browser may still be reading it.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="htmlContent"/> is <see langword="null"/>.</exception>
    public static async Task OpenHtmlInBrowserAsync(string htmlContent, string? cacheFolderPath = null)
    {
        ThrowHelper.ThrowIfNull(htmlContent, nameof(htmlContent));

        var filePath = CreateHtmlFilePath(cacheFolderPath);
        await File.WriteAllTextAsync(filePath, htmlContent, Encoding.UTF8).ConfigureAwait(false);

        OpenUrlOrFileInDefaultApp(filePath);
    }

    /// <summary>
    /// Opens the specified file or directory path in the operating system's default file manager
    /// (e.g., Windows Explorer, macOS Finder, or Linux File Manager).
    /// </summary>
    /// <param name="filePath">The path of the file to select or directory to open.</param>
    /// <remarks>Failures to launch the file manager are written to <see cref="Debug"/> and not rethrown.</remarks>
    /// <exception cref="ArgumentException"><paramref name="filePath"/> is null or white space.</exception>
    public static void ShowInFileManager(string filePath)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(filePath, "The file path cannot be null or white space.", nameof(filePath));

        var fullPath = Path.GetFullPath(filePath);

        try
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{fullPath}\"") { UseShellExecute = true });
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                Process.Start(new ProcessStartInfo("open", $"-R \"{fullPath}\"") { UseShellExecute = true });
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                // xdg-open cannot select a file, so the parent directory is opened instead.
                var directory = Path.GetDirectoryName(fullPath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Process.Start(new ProcessStartInfo("xdg-open", $"\"{directory}\"") { UseShellExecute = true });
                }
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to open file manager: {ex.Message}");
        }
    }

    /// <summary>
    /// Opens a URL or file path using the default application registered in the host operating system.
    /// </summary>
    /// <param name="urlOrPath">The URL or file path.</param>
    /// <remarks>Do not pass untrusted input: shell execution can launch any registered handler or executable.</remarks>
    /// <exception cref="ArgumentException"><paramref name="urlOrPath"/> is null or white space.</exception>
    /// <exception cref="System.ComponentModel.Win32Exception">No launch strategy succeeded.</exception>
    public static void OpenUrlOrFileInDefaultApp(string urlOrPath)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(urlOrPath, "The URL or path cannot be null or white space.", nameof(urlOrPath));

        try
        {
            Process.Start(new ProcessStartInfo(urlOrPath) { UseShellExecute = true });
        }
        catch (Exception)
        {
            // Some hosts reject UseShellExecute, so each OS falls back to its own opener.
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                urlOrPath = urlOrPath.Replace("&", "^&");
                Process.Start(new ProcessStartInfo("cmd", $"/c start \"\" \"{urlOrPath}\"") { CreateNoWindow = true });
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                Process.Start(new ProcessStartInfo("xdg-open", urlOrPath) { CreateNoWindow = true });
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                Process.Start(new ProcessStartInfo("open", urlOrPath) { CreateNoWindow = true });
            }
            else
            {
                throw;
            }
        }
    }

    /// <summary>
    /// Waits for the process to create its main window handle within a specified timeout.
    /// </summary>
    /// <param name="process">The process to wait for.</param>
    /// <param name="timeout">The maximum time to wait.</param>
    /// <returns><see langword="true"/> if the window handle was found in time; <see langword="false"/> on timeout or if the process exited.</returns>
    /// <remarks>Blocks the calling thread.</remarks>
    /// <exception cref="ArgumentNullException"><paramref name="process"/> is <see langword="null"/>.</exception>
    public static bool WaitForMainWindowHandle(this Process process, TimeSpan timeout)
    {
        ThrowHelper.ThrowIfNull(process, nameof(process));

        var stopwatch = Stopwatch.StartNew();
        while (stopwatch.Elapsed < timeout)
        {
            process.Refresh();
            if (process.HasExited)
            {
                return false;
            }

            if (process.MainWindowHandle != IntPtr.Zero)
            {
                // UWP and modern apps need a moment to create their child controls.
                Thread.Sleep(500);
                return true;
            }

            Thread.Sleep(100);
        }

        return false;
    }

    // --- Helpers ---

    /// <summary>
    /// Creates the start info for a supported script type.
    /// </summary>
    /// <param name="path">The path to the script file.</param>
    /// <returns>The start info, or <see langword="null"/> if the extension is unsupported.</returns>
    private static ProcessStartInfo? CreateScriptStartInfo(string path)
    {
        string fileName;
        string arguments;
        switch ((Path.GetExtension(path) ?? string.Empty).ToLowerInvariant())
        {
            case ".bat":
                fileName = "cmd.exe";
                arguments = $@"/C ""{path}""";
                break;
            case ".ps1":
                fileName = "powershell.exe";
                arguments = $@"""&'{path}'""";
                break;
            case ".sh":
                fileName = "/bin/bash";
                arguments = path;
                break;
            default:
                return null;
        }

        return new ProcessStartInfo(fileName, arguments)
        {
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };
    }

    /// <summary>
    /// Creates a unique HTML file path and ensures its folder exists.
    /// </summary>
    /// <param name="cacheFolderPath">The folder, or null or white space for the system Temp folder.</param>
    /// <returns>The full path of the new file. The file itself is not created.</returns>
    private static string CreateHtmlFilePath(string? cacheFolderPath)
    {
        var folder = string.IsNullOrWhiteSpace(cacheFolderPath) ? Path.GetTempPath() : cacheFolderPath;
        Directory.CreateDirectory(folder);

        return Path.Combine(folder, $"source_{Guid.NewGuid():N}.html");
    }
    #endregion
}
