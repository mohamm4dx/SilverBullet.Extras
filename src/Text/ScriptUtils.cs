using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace SilverBullet.Extras;

/// <summary>
/// Provides static helpers that analyze SilverBullet script text (<c>SvbScript</c> content).
/// All members are stateless apart from a shared <see cref="Regex"/> instance.
/// </summary>
public static class ScriptUtils
{
    #region Constants
    private const string DefaultLabelPrefix = "#";
    private const string BeginScriptTag = "BEGIN SCRIPT";
    #endregion

    #region Fields
    private static readonly Regex VariableDeclarationRegex = new(
        @"(?:->|SET)\s+(?:VAR|VARS|CAP)(?:\s+[a-zA-Z0-9_]+)?\s*""([^""]+)""",
        RegexOptions.Compiled);
    #endregion

    #region Methods
    // --- Public API ---

    /// <summary>
    /// Determines whether the script contains a block with the given name.
    /// </summary>
    /// <param name="script">The script text to search. Null, empty, or whitespace returns <c>false</c>.</param>
    /// <param name="blockName">The block name to find. Null, empty, or whitespace returns <c>false</c>.</param>
    /// <param name="isBasicCheck"><c>true</c> to only test whether the script contains <paramref name="blockName"/>; <c>false</c> to match it as the first word of a line, after an optional label.</param>
    /// <param name="comparisonType">The comparison rule used for all matching.</param>
    /// <returns><c>true</c> if the block is found; otherwise <c>false</c>, including when an internal error is logged.</returns>
    public static bool HasBlock([NotNullWhen(true)] string? script, [NotNullWhen(true)] string? blockName, bool isBasicCheck = false, StringComparison comparisonType = StringComparison.OrdinalIgnoreCase)
    {
        if (string.IsNullOrWhiteSpace(script) || string.IsNullOrWhiteSpace(blockName))
            return false;

        // Cheap rejection before the line-by-line scan.
        if (!script.Contains(blockName, comparisonType))
            return false;

        if (isBasicCheck) return true;

        try
        {
            ReadOnlySpan<char> remaining = script.AsSpan();
            while (remaining.Length > 0)
            {
                var span = ReadLine(ref remaining).TrimStart();
                if (span.IsEmpty) continue;

                if (!TryStripLabel(ref span, comparisonType)) continue;

                int endOfWord = span.IndexOf(' ');
                var firstWord = endOfWord == -1 ? span : span[..endOfWord];

                if (firstWord.Equals(blockName.AsSpan(), comparisonType))
                    return true;
            }
        }
        catch (Exception ex)
        {
            DefaultLogger.Logger?.Log(LogLevel.Warning, $"Error in {nameof(HasBlock)}: {ex.Message}", ex);
        }

        return false;
    }

    /// <summary>
    /// Determines whether the script contains a <c>BEGIN SCRIPT</c> section of the given type.
    /// </summary>
    /// <param name="script">The script text to search. Null, empty, or whitespace returns <c>false</c>.</param>
    /// <param name="codeType">The script type to find, such as an engine name. Null, empty, or whitespace returns <c>false</c>.</param>
    /// <param name="isBasicCheck"><c>true</c> to only test that the script contains both <c>BEGIN SCRIPT</c> and <paramref name="codeType"/>; <c>false</c> to match the type as the whole word after <c>BEGIN SCRIPT</c>.</param>
    /// <param name="comparisonType">The comparison rule used for all matching.</param>
    /// <returns><c>true</c> if the section is found; otherwise <c>false</c>, including when an internal error is logged.</returns>
    public static bool HasScript([NotNullWhen(true)] string? script, [NotNullWhen(true)] string? codeType, bool isBasicCheck = false, StringComparison comparisonType = StringComparison.OrdinalIgnoreCase)
    {
        if (string.IsNullOrWhiteSpace(script) || string.IsNullOrWhiteSpace(codeType))
            return false;

        if (!script.Contains(BeginScriptTag, comparisonType) || !script.Contains(codeType, comparisonType))
            return false;

        if (isBasicCheck) return true;

        try
        {
            ReadOnlySpan<char> remaining = script.AsSpan();
            while (remaining.Length > 0)
            {
                var span = ReadLine(ref remaining).TrimStart();
                if (span.IsEmpty) continue;

                if (!TryStripLabel(ref span, comparisonType)) continue;

                if (!span.StartsWith(BeginScriptTag.AsSpan(), comparisonType)) continue;

                // Require a boundary so "BEGIN SCRIPTCSharp" is not read as "BEGIN SCRIPT" + "CSharp".
                if (span.Length == BeginScriptTag.Length || !char.IsWhiteSpace(span[BeginScriptTag.Length])) continue;

                span = span[BeginScriptTag.Length..].TrimStart();

                // Whole-word match: "CSharp" must not match "CSharpXYZ".
                if (span.StartsWith(codeType.AsSpan(), comparisonType)
                    && (span.Length == codeType.Length || char.IsWhiteSpace(span[codeType.Length])))
                    return true;
            }
        }
        catch (Exception ex)
        {
            DefaultLogger.Logger?.Log(LogLevel.Warning, $"Error in {nameof(HasScript)}: {ex.Message}", ex);
        }

        return false;
    }

    /// <summary>
    /// Extracts the distinct variable names declared in the script.
    /// </summary>
    /// <param name="script">The script text to scan. Null, empty, or whitespace returns an empty array.</param>
    /// <returns>An array of distinct names, compared case-insensitively. Comma-separated declarations are split and trimmed; the array is empty when none are found.</returns>
    public static string[] GetListOfVariables(string? script)
    {
        if (string.IsNullOrWhiteSpace(script)) return [];

        var variables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var matches = VariableDeclarationRegex.Matches(script);

        foreach (Match match in matches)
        {
            var value = match.Groups[1].Value;
            if (string.IsNullOrWhiteSpace(value)) continue;

            if (value.Contains(','))
            {
                var splitVars = value.Split([','], StringSplitOptions.RemoveEmptyEntries);

                foreach (var v in splitVars)
                {
                    var trimmed = v.Trim();
                    if (!string.IsNullOrEmpty(trimmed))
                    {
                        variables.Add(trimmed);
                    }
                }
            }
            else
            {
                variables.Add(value.Trim());
            }
        }

        return variables.ToArray();
    }

    // --- Helpers ---

    private static ReadOnlySpan<char> ReadLine(ref ReadOnlySpan<char> remaining)
    {
        int newlineIndex = remaining.IndexOfAny('\r', '\n');
        if (newlineIndex == -1)
        {
            var last = remaining;
            remaining = default;
            return last;
        }

        var line = remaining.Slice(0, newlineIndex);
        // Treat \r\n as a single terminator.
        int skip = remaining[newlineIndex] == '\r' && remaining.Length > newlineIndex + 1 && remaining[newlineIndex + 1] == '\n' ? 2 : 1;
        remaining = remaining.Slice(newlineIndex + skip);
        return line;
    }

    // Returns false when the line is only a label with no statement after it.
    private static bool TryStripLabel(ref ReadOnlySpan<char> span, StringComparison comparisonType)
    {
        if (!span.StartsWith(DefaultLabelPrefix.AsSpan(), comparisonType)) return true;

        int spaceIndex = span.IndexOf(' ');
        if (spaceIndex == -1) return false;

        span = span[(spaceIndex + 1)..].TrimStart();
        return true;
    }
    #endregion
}
