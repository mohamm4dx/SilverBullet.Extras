using System.Text;
using System.Text.RegularExpressions;

namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for path and file name string manipulation.
/// Works only on strings and does not perform file I/O.
/// </summary>
public static class PathExtensions
{
    #region Fields
    private static readonly char[] _invalidFileNameChars = Path.GetInvalidFileNameChars();

    // Escaped character classes for the Regex patterns below.
    private static readonly string _invalidPathCharsStr = Regex.Escape(new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars()));
    private static readonly string _invalidFileNameCharsStr = Regex.Escape(new string(_invalidFileNameChars));

    // Matches invalid characters and trailing dots.
    private static readonly Regex _invalidPathRegex = new($@"([{_invalidPathCharsStr}]*\.+$)|([{_invalidPathCharsStr}]+)", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex _invalidFileNameRegex = new($@"([{_invalidFileNameCharsStr}]*\.+$)|([{_invalidFileNameCharsStr}]+)", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    #endregion

    #region Methods
    /// <summary>
    /// Sanitizes a full path string by replacing or removing invalid path characters and trailing dots.
    /// </summary>
    /// <param name="path">The original path string.</param>
    /// <param name="replacement">The character to replace invalid characters with. If null, invalid characters are removed.</param>
    /// <returns>A sanitized path string, or an empty string if <paramref name="path"/> is null, empty, or whitespace.</returns>
    public static string SanitizePath(this string? path, char? replacement = null)
    {
        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;

        string replacementStr = replacement?.ToString() ?? string.Empty;
        return _invalidPathRegex.Replace(path, replacementStr);
    }

    /// <summary>
    /// Converts a string into a valid file name or path segment.
    /// Removes invalid characters and trailing dots, which Windows does not allow.
    /// </summary>
    /// <param name="path">The string to convert into a valid file name.</param>
    /// <param name="underscore">If true, replaces invalid characters with '_'. Otherwise, removes them.</param>
    /// <returns>A valid file name, or an empty string if <paramref name="path"/> is null, empty, or whitespace.</returns>
    public static string MakeValidFileName(this string? path, bool underscore = true)
    {
        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;

        string replacement = underscore ? "_" : string.Empty;
        return _invalidFileNameRegex.Replace(path, replacement);
    }

    /// <summary>
    /// Sanitizes a standalone file name without using Regex.
    /// Replaces or removes invalid file name characters and removes trailing dots.
    /// </summary>
    /// <param name="fileName">The raw file name to sanitize.</param>
    /// <param name="underscore">If true, invalid characters are replaced with '_'. Otherwise, they are removed.</param>
    /// <returns>A sanitized file name, or an empty string if <paramref name="fileName"/> is null, empty, or whitespace.</returns>
    public static string SanitizeFileName(this string? fileName, bool underscore = true)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return string.Empty;

        // Fast path: nothing to change.
        if (fileName.AsSpan().IndexOfAny(_invalidFileNameChars) < 0 && !fileName.EndsWith('.'))
            return fileName;

        var sb = new StringBuilder(fileName.Length);

        foreach (char c in fileName)
        {
            if (Array.IndexOf(_invalidFileNameChars, c) >= 0)
            {
                if (underscore)
                    sb.Append('_');
            }
            else
            {
                sb.Append(c);
            }
        }

        // Windows does not allow a trailing dot.
        while (sb.Length > 0 && sb[^1] == '.')
        {
            sb.Length--;
        }

        return sb.ToString();
    }

    /// <summary>
    /// Checks lexical containment. Does not resolve symlinks or enforce access control.
    /// </summary>
    /// <param name="path">The target path to evaluate.</param>
    /// <param name="baseDirPath">The base directory path.</param>
    /// <returns>
    /// <c>true</c> if <paramref name="path"/> is inside <paramref name="baseDirPath"/>; otherwise <c>false</c>.
    /// Returns <c>false</c> if either argument is empty, the same directory, or cannot be resolved to a full path.
    /// </returns>
    /// <remarks>
    /// Comparison ignores case on Windows only.
    /// </remarks>
    public static bool IsSubPathOf(this string? path, string? baseDirPath)
    {
        if (string.IsNullOrWhiteSpace(path) || string.IsNullOrWhiteSpace(baseDirPath))
            return false;

        string normalizedPath;
        string normalizedBaseDir;

        try
        {
            normalizedPath = Path.GetFullPath(path);
            normalizedBaseDir = Path.GetFullPath(baseDirPath);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or PathTooLongException)
        {
            return false;
        }

        // Ensure the base ends with a separator so "C:\Safe" does not match "C:\SafeEvil".
        if (!normalizedBaseDir.EndsWith(Path.DirectorySeparatorChar))
        {
            normalizedBaseDir += Path.DirectorySeparatorChar;
        }

        return normalizedPath.Length > normalizedBaseDir.Length && normalizedPath.StartsWith(normalizedBaseDir,
            Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
    }

    /// <summary>
    /// Replaces backslashes with forward slashes so paths can be compared or stored in one format.
    /// </summary>
    /// <param name="path">The path string to normalize.</param>
    /// <returns>The normalized path, or an empty string if <paramref name="path"/> is null, empty, or whitespace.</returns>
    public static string ToStandardPath(this string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
            return string.Empty;

        return path.Replace('\\', '/');
    }
    #endregion
}
