using System.Text.Json;
using System.Globalization;
using System.IO.Compression;
using System.Text;
using System.Text.RegularExpressions;

namespace SilverBullet.Extras;

/// <summary>
/// Extension methods for strings.
/// </summary>
public static class StringExtensions
{
    #region Methods
    /// <summary>Transforms a string. Null, empty and unknown transformations preserve the input.</summary>
    [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(input))]
    public static string? TransformString(this string? input, StringTransformation transformation)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return transformation switch
        {
            StringTransformation.Lowercase => input.ToLowerInvariant(),
            StringTransformation.Uppercase => input.ToUpperInvariant(),
            StringTransformation.UrlEncode => Uri.EscapeDataString(input),
            StringTransformation.UrlDecode => Uri.UnescapeDataString(input),
            StringTransformation.Trim => input.Trim(),
            StringTransformation.HtmlEncode => System.Net.WebUtility.HtmlEncode(input),
            StringTransformation.HtmlDecode => System.Net.WebUtility.HtmlDecode(input),
            StringTransformation.AsciiDigits => input.ToAsciiDigits(),
            StringTransformation.PersianDigits => input.ToPersianDigits(),
            StringTransformation.NormalizeUnicode => input.Normalize(),
            _ => input,
        };
    }

    /// <summary>Applies transformations from left to right, including repeated steps.</summary>
    [return: System.Diagnostics.CodeAnalysis.NotNullIfNotNull(nameof(input))]
    public static string? TransformString(this string? input, params StringTransformation[] transformations)
    {
        ThrowHelper.ThrowIfNull(transformations);
        foreach (var step in transformations)
            input = input.TransformString(step);
        return input;
    }

    /// <summary>Maps Persian and Arabic-Indic digits to ASCII digits, preserving all other characters.</summary>
    public static string ToAsciiDigits(this string text) => MapDigits(text, '0');

    /// <summary>Maps ASCII and Arabic-Indic digits to Persian digits, preserving all other characters.</summary>
    public static string ToPersianDigits(this string text) => MapDigits(text, '۰');

    private static string MapDigits(string text, char zero)
    {
        ThrowHelper.ThrowIfNull(text);
        char[]? result = null;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            int digit = c switch
            {
                >= '0' and <= '9' => c - '0',
                >= '۰' and <= '۹' => c - '۰',
                >= '٠' and <= '٩' => c - '٠',
                _ => -1
            };
            if (digit < 0 || c == zero + digit) continue;
            result ??= text.ToCharArray();
            result[i] = (char)(zero + digit);
        }
        return result is null ? text : new string(result);
    }

    // --- Public API ---
    /// <summary>
    /// Replaces literal values of \n, \r\n and \t with the actual escape codes.
    /// </summary>
    /// <param name="str">The string to unescape</param>
    /// <param name="useEnvNewLine">Whether to unescape both \n and \r\n with the Environment.NewLine</param>
    /// <returns>The string with unescaped escape sequences.</returns>
    public static string Unescape(this string str, bool useEnvNewLine = false)
    {
        // Unescape only \n etc. not \\n
        str = Regex.Replace(str, @"(?<!\\)\\r\\n", useEnvNewLine ? Environment.NewLine : "\r\n");
        str = Regex.Replace(str, @"(?<!\\)\\n", useEnvNewLine ? Environment.NewLine : "\n");
        str = Regex.Replace(str, @"(?<!\\)\\t", "\t");

        // Replace \\n with \n
        return new StringBuilder(str)
            .Replace(@"\\r\\n", @"\r\n")
            .Replace(@"\\n", @"\n")
            .Replace(@"\\t", @"\t")
            .ToString();
    }

    /// <summary>
    /// Compatibility entry point. Use the extension defined by PathExtensions for lexical path comparison.
    /// </summary>
    /// <param name="path">The path to check (the potential subdirectory).</param>
    /// <param name="baseDirPath">The base directory path to check against.</param>
    /// <returns>True if <paramref name="path"/> is a subdirectory or file within <paramref name="baseDirPath"/>, otherwise false.</returns>
    public static bool IsSubPathOf(string path, string baseDirPath) => PathExtensions.IsSubPathOf(path, baseDirPath);

    /// <summary>
    /// Returns <paramref name="str"/> with the minimal concatenation of <paramref name="ending"/> (starting from end) that
    /// results in satisfying .EndsWith(ending).
    /// </summary>
    /// <example>"hel".WithEnding("llo") returns "hello", which is the result of "hel" + "lo".</example>
    /// <param name="str">The initial string.</param>
    /// <param name="ending">The ending string that should be appended minimally.</param>
    /// <returns>The resulting string after minimal concatenation.</returns>
    public static string WithEnding(this string str, string ending)
    {
        ThrowHelper.ThrowIfNull(str, nameof(str));

        string result = str;

        // Right() is 1-indexed, so include these cases
        // * Append no characters
        // * Append up to N characters, where N is ending length
        for (int i = 0; i <= ending.Length; i++)
        {
            string tmp = result + ending.Right(i);
            if (tmp.EndsWith(ending))
                return tmp;
        }

        return result;
    }

    /// <summary>Gets the rightmost <paramref name="length" /> characters from a string.</summary>
    /// <param name="value">The string to retrieve the substring from. Must not be null.</param>
    /// <param name="length">The number of characters to retrieve.</param>
    /// <returns>The substring.</returns>
    public static string Right(this string value, int length)
    {
        ThrowHelper.ThrowIfNull(value);
        ThrowHelper.ThrowIfNegative(length);

        return (length < value.Length) ? value.Substring(value.Length - length) : value;
    }

    /// <summary>
    /// Generates a random string of the specified length, optionally converting all characters to lowercase.
    /// This method creates a random string consisting of uppercase letters (A-Z) by default.
    /// </summary>
    /// <param name="size">The desired length of the generated random string. Must be a positive integer.</param>
    /// <param name="lowerCase">Indicates whether the generated string should be in lowercase.
    /// If true, the result will be converted to lowercase; otherwise, it will remain in uppercase.</param>
    /// <returns>A randomly generated string of the specified length. The default character set is uppercase letters.</returns>
    public static string RandomString(int size, bool lowerCase = false)
    {
        var builder = new StringBuilder();
        var random = new Random();
        char ch;
        for (int i = 0; i < size; i++)
        {
            ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
            builder.Append(ch);
        }
        return !lowerCase ? builder.ToString() : builder.ToString().ToLower();
    }

    /// <summary>
    /// Generates a random string by creating a new GUID and returning one of its segments.
    /// The number of segments to choose from is limited by the maxValue parameter.
    /// </summary>
    /// <param name="maxValue">The maximum number of segments to select from the GUID.
    /// Defaults to 2, meaning that it can return one of the first two segments of the GUID.</param>
    /// <param name="lowerCase">If true, the returned segment will be in lowercase.</param>
    /// <returns>A randomly selected segment from a newly generated GUID, converted to a string.</returns>
    public static string RandomGuid(int maxValue = 2, bool lowerCase = false)
    {
        var guid = Guid.NewGuid().ToString().Split('-')[new Random().Next(maxValue)];
        return !lowerCase ? guid : guid.ToLower();
    }

    /// <summary>
    /// Compresses a string using Deflate and returns a Base64-encoded string.
    /// </summary>
    /// <param name="uncompressedString">The string to compress.</param>
    /// <returns>A Base64-encoded string of the compressed data.</returns>
    public static string Compress(this string uncompressedString)
    {
        return Encoding.UTF8.GetBytes(uncompressedString).Compress();
    }

    /// <summary>
    /// Compresses a string and returns a deflate compressed, Base64 encoded string.
    /// </summary>
    /// <param name="uncompressed">The byte array to compress.</param>
    /// <returns>A Base64-encoded string of the compressed data.</returns>
    public static string Compress(this byte[] uncompressed)
    {
        ThrowHelper.ThrowIfNull(uncompressed, nameof(uncompressed));
        using var output = new MemoryStream();
        using (var compressor = new DeflateStream(output, CompressionLevel.Fastest, leaveOpen: true))
            compressor.Write(uncompressed, 0, uncompressed.Length);
        return Convert.ToBase64String(output.GetBuffer(), 0, (int)output.Length);
    }

    /// <summary>
    /// Decompresses a deflate compressed, Base64 encoded string and returns an uncompressed string.
    /// </summary>
    /// <param name="compressedString">String to decompress.</param>
    public static string Decompress(this string compressedString)
        => compressedString.Decompress(int.MaxValue);

    /// <summary>Decodes Base64 Deflate data as UTF-8, limiting the expanded byte count.</summary>
    /// <param name="compressedString">The Base64 text returned by Compress.</param>
    /// <param name="maxBytes">Maximum number of decompressed bytes, not characters.</param>
    /// <exception cref="InvalidDataException">The expanded data exceeds the limit or the Deflate stream is invalid.</exception>
    public static string Decompress(this string compressedString, int maxBytes)
    {
        using var input = new MemoryStream(Convert.FromBase64String(compressedString));
        using var deflate = new DeflateStream(input, CompressionMode.Decompress);
        return GZipExtensions.ReadText(deflate, maxBytes);
    }

    /// <summary>
    /// Wraps the specified text in double quotes.
    /// </summary>
    /// <param name="text">The string to be quoted.</param>
    /// <returns>The string wrapped in double quotes.</returns>
    public static string Quote(this string text)
    {
        return SurroundWith(text, "\"");
    }

    /// <summary>
    /// Surrounds the specified text with the given surrounding characters.
    /// </summary>
    /// <param name="text">The string to be surrounded.</param>
    /// <param name="surrounds">The characters to use for surrounding the text.</param>
    /// <returns>The original string wrapped in the specified surrounding characters.</returns>
    public static string SurroundWith(this string text, string surrounds)
    {
        return surrounds + text + surrounds;
    }

    /// <summary>
    /// Retrieves a substring from the beginning of the input string until a specified delimiter is found.
    /// If the delimiter is not found, or if the input string is null or whitespace,
    /// returns an empty string.
    /// </summary>
    /// <param name="text">The input string from which to extract the substring.</param>
    /// <param name="stopAt">The delimiter string that indicates where to stop extracting the substring.</param>
    /// <returns>A substring from the beginning of the input string up to, but not including,
    /// the specified delimiter. Returns an empty string if the input is null, whitespace,
    /// or if the delimiter is not found.</returns>
    public static string GetUntilOrEmpty(this string text, string stopAt)
    {
        if (!string.IsNullOrWhiteSpace(text))
        {
            int charLocation = text.IndexOf(stopAt, StringComparison.Ordinal);
            if (charLocation > 0)
            {
                return text.Substring(0, charLocation);
            }
        }
        return string.Empty; // Return an empty string if the input is null, whitespace, or if the delimiter is not found.
    }

    /// <summary>
    /// Pads the string on the left side to reach the nearest multiple of the specified factor.
    /// The padding character can be specified and defaults to '0'.
    /// </summary>
    /// <param name="str">The string to pad.</param>
    /// <param name="factor">The factor that defines the nearest multiple length.</param>
    /// <param name="paddingCharacter">The character to use for padding; defaults to '0'.</param>
    /// <returns>The left-padded string so that its length is a multiple of the specified factor.</returns>
    /// <exception cref="ArgumentNullException">Thrown if the provided string is null.</exception>
    public static string PadLeftToNearestMultiple(this string str, int factor, char paddingCharacter = '0')
    {
        ThrowHelper.ThrowIfNull(str, nameof(str));
        int totalWidth = (int)Math.Ceiling((double)str.Length / (double)factor) * factor;
        return str.PadLeft(totalWidth, paddingCharacter);
    }

    /// <summary>
    /// Splits the input string into chunks of the specified size.
    /// Optionally allows the last chunk to be shorter than specified.
    /// </summary>
    /// <param name="str">The string to split into chunks.</param>
    /// <param name="chunkSize">The size of each chunk to create from the input string.</param>
    /// <param name="lastChunkCanBeShorter">Indicates whether the last chunk can be shorter than the specified chunk size.</param>
    /// <returns>An array of strings representing the chunks of the input string.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown if <paramref name="lastChunkCanBeShorter"/> is false and the input string's length is not a multiple of chunkSize.
    /// </exception>
    public static IEnumerable<string> SplitInChunks(this string str, int chunkSize, bool lastChunkCanBeShorter = true)
    {
        if (string.IsNullOrEmpty(str))
        {
            yield break;
        }

        ThrowHelper.ThrowIfInvalidArgument(chunkSize <= 0, "Chunk size must be greater than zero.", nameof(chunkSize));

        if (!lastChunkCanBeShorter)
        {
            ThrowHelper.ThrowIfInvalidArgument(str.Length % chunkSize != 0,
                $"The input string's length ({str.Length}) must be a multiple of the chunk size ({chunkSize})");
        }

        for (var i = 0; i < str.Length; i += chunkSize)
        {
            var length = Math.Min(chunkSize, str.Length - i);
            yield return str.Substring(i, length);
        }
    }

    /// <summary>
    /// Truncates the <paramref name="input"/> string and appends suffix if the string exceeds the maximum length.
    /// </summary>
    /// <param name="input">The string to truncate.</param>
    /// <param name="maxLength">The maximum length of the string content *before* appending the suffix.</param>
    /// <param name="removeNewLines">If true, newline characters are removed from the result.</param>
    /// <param name="includeLength">If true, the total length of the original string is appended to the suffix (e.g., "... (Total: 5024)").</param>
    /// <returns>The truncated string with the suffix.</returns>
    public static string TruncatePretty(this string input, int maxLength, bool removeNewLines = false, bool includeLength = false)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        if (input.Length <= maxLength)
        {
            return removeNewLines
                ? input.Replace("\r", "").Replace("\n", "")
                : input;
        }

        var truncated = input.Substring(0, maxLength);

        if (removeNewLines)
        {
            truncated = truncated.Replace("\r", "").Replace("\n", "");
        }

        string suffix;
        if (includeLength)
        {
            suffix = $"... (Total: {input.Length})";
        }
        else
        {
            suffix = " [...]";
        }

        return truncated + suffix;
    }

    /// <summary>
    /// Counts how many times a specified substring occurs within the given input string.
    /// </summary>
    /// <param name="input">The input string in which to search for occurrences of <paramref name="text"/>.</param>
    /// <param name="text">The substring whose occurrences are to be counted within the input string.</param>
    /// <returns>
    /// The number of times <paramref name="text"/> occurs in <paramref name="input"/>.
    /// Returns -1 if the <paramref name="text"/> is null, empty, or not found in the input string.
    /// </returns>
    public static int CountOccurrences(this string input, string text)
    {
        var count = 0;
        var i = 0;

        if (string.IsNullOrEmpty(text)) return -1;

        while ((i = input.IndexOf(text, i, StringComparison.Ordinal)) != -1)
        {
            i += text.Length;
            count++;
        }
        return count == 0 ? -1 : count;
    }

    /// <summary>
    /// Counts the number of lines in a given string, based on newline characters.
    /// This method counts the occurrences of line breaks (both \r\n and \n)
    /// to determine how many lines are present in the input string.
    /// </summary>
    /// <param name="input">The input string to count the lines in.</param>
    /// <returns>The number of lines present in the input string.</returns>
    public static int CountLines(this string input)
    {
#if NET11_0_OR_GREATER
        return 1 + input.AsSpan().Count('\n');
#else
        int lines = 1;
        foreach (char c in input) if (c == '\n') lines++;
        return lines;
#endif
    }

    /// <summary>
    /// Converts each word in the specified string to title case, meaning the first letter
    /// of each word is capitalized while the rest are in lowercase.
    /// This method yields characters one by one to form the title-cased words.
    /// </summary>
    /// <param name="input">The input string to be converted to title case.</param>
    /// <returns>A sequence of characters representing the string in title case.</returns>
    public static IEnumerable<char> CharsToTitleCase(this string input)
    {
        bool newWord = true; // Flag to track the start of a new word.
        foreach (char c in input)
        {
            if (newWord)
            {
                yield return char.ToUpper(c); // Capitalize the first letter of the word
                newWord = false; // Mark that the current word is being processed
            }
            else
            {
                yield return char.ToLower(c); // Lowercase the rest of the characters
            }
            if (c == ' ') newWord = true; // Detect space to transition to the next word
        }
    }

    /// <summary>
    /// Converts the entire string to title case using invariant culture rules.
    /// This method will capitalize the first letter of each word and lowercases the others.
    /// </summary>
    /// <param name="input">The input string to be converted to title case.</param>
    /// <returns>The title cased string.</returns>
    public static string ToTitleCase(this string input) =>
        CultureInfo.InvariantCulture.TextInfo.ToTitleCase(input.ToLower());

    /// <summary>
    /// Converts a Base64 encoded string into a byte array.
    /// This method handles padding in case the string's length is not a multiple of 4,
    /// ensuring it can be properly decoded, unless 'addPadding' is explicitly set to false.
    /// </summary>
    /// <param name="str">The Base64 encoded string to convert.</param>
    /// <param name="addPadding">If true, padding ('=') is added if the length is not a multiple of 4.</param>
    /// <returns>A byte array corresponding to the decoded Base64 string.</returns>
    public static byte[] FromBase64(this string str, bool addPadding = true)
    {
        // Remove any dots from input (for compatibility with non-standard formats)
        var toDecode = str.Replace(".", "");

        if (addPadding)
        {
            // Pad the input if the length is not a multiple of 4
            var remainder = toDecode.Length % 4;
            if (remainder != 0)
            {
                toDecode = toDecode.PadRight(toDecode.Length + (4 - remainder), '=');
            }
        }
        else
        {
            // If padding is disabled, enforce that the length must be a multiple of 4
            ThrowHelper.ThrowIfInvalidFormat(toDecode.Length % 4 != 0,
                "Input string is not a multiple of 4 characters long, and padding was explicitly disabled (addPadding=false). Enable padding or ensure input is correctly formatted.");
        }

        return Convert.FromBase64String(toDecode);
    }

    /// <summary>
    /// Splits the input string using the specified separator and returns the item at the specified index.
    /// If the string does not contain the separator or if an error occurs, it returns either the original string
    /// or a default value if provided.
    /// </summary>
    /// <param name="str">The string to split.</param>
    /// <param name="separator">The separator string to use for splitting.</param>
    /// <param name="index">The index of the item to return from the split results.</param>
    /// <param name="options">Options that specify the return behavior of the split operation.</param>
    /// <param name="defaultValue">The default value to return if no match is found, or an error occurs.</param>
    /// <returns>The value at the specified index of the split string, the original string, or the default value.</returns>
    public static string TrySplit(this string str, string separator, int index, StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries, string? defaultValue = null)
    {
        if (!str.Contains(separator))
            return str;
        try
        {
            return str.Split(separator, options)[index];
        }
        catch
        {
            if (defaultValue == null) return str;
            return defaultValue;
        }
    }

    /// <summary>
    /// Returns the last item from the split results of the input string using the specified separator.
    /// If no match is found or an error occurs, it returns the original string or a default value if provided.
    /// </summary>
    /// <param name="str">The string to split.</param>
    /// <param name="separator">The separator string to use for the split operation.</param>
    /// <param name="options">Options that specify the return behavior of the split operation.</param>
    /// <param name="defaultValue">The default value to return if no match is found, or an error occurs.</param>
    /// <returns>The last element from the split string, the original string, or the default value.</returns>
    public static string TryLastSplit(this string str, string separator, StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries, string? defaultValue = null)
    {
        try
        {
            return str.Split(separator, options).Last();
        }
        catch
        {
            if (defaultValue == null) return str;
            return defaultValue;
        }
    }

    /// <summary>
    /// Validates if the input string is a valid JSON string.
    /// This method attempts to parse the string into a JSON token,
    /// returning true if successful; otherwise, false.
    /// </summary>
    /// <param name="str">The string to validate as JSON.</param>
    /// <returns>True if the string is valid JSON; otherwise, false.</returns>
    public static bool IsJson([System.Diagnostics.CodeAnalysis.NotNullWhen(true)] this string? str)
    {
        if (string.IsNullOrWhiteSpace(str)) return false;
        try
        {
            using var document = JsonDocument.Parse(str);
            return true;
        }
        catch (JsonException) { return false; }
        catch (ArgumentException) { return false; }
    }

    /// <summary>
    /// Removes invalid characters from a string.
    /// This method uses regular expressions to find and eliminate characters
    /// that are not valid for file names or paths, based on the system's settings.
    /// </summary>
    /// <param name="str">The input string from which to remove invalid characters.</param>
    /// <returns>A cleaned string with invalid characters removed.</returns>
    public static string RemoveInvalidChars(this string str)
    {
        var regexSearch = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
        return new Regex(string.Format("[{0}]", Regex.Escape(regexSearch)))
            .Replace(str, string.Empty); // Remove invalid characters
    }

    /// <summary>
    /// Determines whether the specified string is a valid URL.
    /// This method checks if the string can be parsed into a valid absolute URI
    /// with HTTP or HTTPS schemes.
    /// </summary>
    /// <param name="str">The string to validate as a URL.</param>
    /// <returns>True if the string is a valid URL; otherwise, false.</returns>
    public static bool IsUrl(this string str)
    {
        return Uri.TryCreate(str, UriKind.Absolute, out var result) &&
               (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
    }

    /// <summary>
    /// Converts a string of key-value pairs into a dictionary.
    /// The string is split using the specified characters and further splits each part by '='.
    /// </summary>
    /// <param name="str">The input string containing key-value pairs to convert.</param>
    /// <param name="splitChar">An array of characters to use for splitting the string into pairs.</param>
    /// <param name="options">Options for split operation to determine how to handle empty entries.</param>
    /// <returns>A dictionary containing the parsed key-value pairs.</returns>
    public static Dictionary<string, string> ToDictionary(this string str, string[] splitChar,
        StringSplitOptions options = StringSplitOptions.None)
    {
        return str.Split(splitChar, options)
                  .Select(part => part.Split('='))
                  .Where(part => part.Length == 2)
                  .ToDictionary(sp => sp[0], sp => sp[1]);
    }

    /// <summary>
    /// Converts a string of key-value pairs into a dictionary with object values.
    /// The string is split using the specified characters and further splits each part by '='.
    /// </summary>
    /// <param name="str">The input string containing key-value pairs to convert.</param>
    /// <param name="splitChar">An array of characters to use for splitting the string into pairs.</param>
    /// <param name="options">Options for split operation to determine how to handle empty entries.</param>
    /// <returns>A dictionary containing the parsed key-value pairs where values are of type object.</returns>
    public static Dictionary<string, object> ToDictionaryObject(this string str, string[] splitChar,
        StringSplitOptions options = StringSplitOptions.None)
    {
        return str.Split(splitChar, options)
                  .Select(part => part.Split('='))
                  .Where(part => part.Length == 2)
                  .ToDictionary(sp => sp[0], sp => (object)sp[1]);
    }

    /// <summary>
    /// Converts a string of key-value pairs into a dictionary using a specified character for splitting.
    /// The resulting pairs are determined by the default '=' character.
    /// </summary>
    /// <param name="str">The input string containing key-value pairs to convert.</param>
    /// <param name="splitChar">The character to use for splitting the string into pairs. Defaults to ';'.</param>
    /// <returns>A dictionary containing the parsed key-value pairs.</returns>
    public static Dictionary<string, string> ToDictionary(this string str, string splitChar = ";")
    {
        return str.Split(splitChar)
                  .Select(part => part.Split('='))
                  .Where(part => part.Length == 2)
                  .ToDictionary(sp => sp[0], sp => sp[1]);
    }

    /// <summary>
    /// Converts a string of key-value pairs into a dictionary based on a regex pattern and specified character for splitting.
    /// </summary>
    /// <param name="str">The input string containing key-value pairs to convert.</param>
    /// <param name="pattern">The regex pattern used to match the key-value pairs.</param>
    /// <param name="splitChar">The character to use for splitting matched pairs.</param>
    /// <param name="splitCount">The maximum number of substrings to return when splitting.</param>
    /// <returns>A dictionary of key-value pairs extracted based on the regex pattern.</returns>
    public static Dictionary<string, string> ToDictionary(this string str, string pattern,
        string splitChar, int splitCount = 2)
    {
        return Enumerable.Cast<Match>(Regex.Matches(str, pattern))
            .Select(m => m.Value.TrimStart('(').TrimEnd(')').Split(splitChar, splitCount))
            .Where(part => part.Length == 2)
            .ToDictionary(sp => sp[0], sp => sp[1]);
    }

    /// <summary>
    /// Converts a Base64 encoded string into a <see cref="MemoryStream"/>.
    /// This method takes a Base64 string and decodes it into a byte array,
    /// which is then used to create a <see cref="MemoryStream"/> for further processing.
    /// </summary>
    /// <param name="base64">The Base64 encoded string to convert.</param>
    /// <returns>A <see cref="MemoryStream"/> representing the decoded byte array from the Base64 string.</returns>
    public static MemoryStream Base64ToBytes(this string base64)
    {
        return new(base64.FromBase64()); // Decode Base64 and create MemoryStream
    }

    /// <summary>
    /// Extracts multiple substrings between two substrings. If no matches are found, an empty array is returned.
    /// </summary>
    /// <param name="self">The string to search for substrings</param>
    /// <param name="left">The starting substring</param>
    /// <param name="right">The ending substring</param>
    /// <param name="startIndex">The index to start searching from</param>
    /// <param name="comparison">The string comparison method</param>
    /// <param name="limit">The maximum number of substrings to find</param>
    /// <exception cref="ArgumentNullException">Thrown if one of the parameters is null or empty.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the start index exceeds the string length.</exception>
    /// <returns>Returns an array of substrings that match the pattern or an empty array if no matches are found.</returns>
    public static string[] SubstringsOrEmpty(this string self, string left, string right,
        int startIndex = 0, StringComparison comparison = StringComparison.Ordinal, int limit = 0)
    {
        if (string.IsNullOrEmpty(self))
            return [];
        ThrowHelper.ThrowIfNullOrEmpty(left, paramName: nameof(left));
        ThrowHelper.ThrowIfNullOrEmpty(right, paramName: nameof(right));
        ThrowHelper.ThrowIf<ArgumentOutOfRangeException>(
            startIndex < 0 || startIndex >= self.Length, nameof(startIndex));

        int currentStartIndex = startIndex;
        int current = limit;
        var strings = new List<string>();
        while (true)
        {
            if (limit > 0)
            {
                --current;
                if (current < 0)
                    break;
            }
            // Find the start position of the left substring.
            int leftPosBegin = self.IndexOf(left, currentStartIndex, comparison);
            if (leftPosBegin == -1)
                break;
            // Calculate the end position of the left substring.
            int leftPosEnd = leftPosBegin + left.Length;
            // Find the start position of the right substring.
            int rightPos = self.IndexOf(right, leftPosEnd, comparison);
            if (rightPos == -1)
                break;
            // Calculate the length of the found substring.
            int length = rightPos - leftPosEnd;
            strings.Add(self.Substring(leftPosEnd, length));
            // Calculate the end position of the right substring.
            currentStartIndex = rightPos + right.Length;
        }
        return strings.ToArray();
    }

    /// <inheritdoc cref="SubstringsOrEmpty"/>
    /// <summary>
    /// Extracts multiple substrings between two substrings. If no matches are found, returns null.
    /// <remarks>
    /// Created for convenience, to write exceptions using the ?? ternary operator.
    /// </remarks>
    /// <example>
    /// str.Substrings("<tag>","</tag>") ?? throw new Exception("Substring not found");
    /// </example>
    ///
    /// <remarks>
    /// Do not forget about the <see cref="SubstringsEx"/> function, which also throws a <see cref="SubstringException"/> if no matches are found.
    /// </remarks>
    /// </summary>
    /// <param name="self">Text to search.</param>
    /// <param name="left">Opening delimiter.</param>
    /// <param name="right">Closing delimiter.</param>
    /// <param name="startIndex">Zero-based search offset.</param>
    /// <param name="comparison">How to compare delimiters.</param>
    /// <param name="limit">Maximum matches; zero means no limit.</param>
    /// <param name="fallback">Value returned when no matches are found.</param>
    /// <returns>Returns an array of substrings that match the pattern or null.</returns>
    public static string[]? Substrings(this string self, string left, string right,
        int startIndex = 0, StringComparison comparison = StringComparison.Ordinal, int limit = 0, string[]? fallback = null)
    {
        var result = SubstringsOrEmpty(self, left, right, startIndex, comparison, limit);
        return result.Length > 0 ? result : fallback;
    }

    /// <inheritdoc cref="SubstringsOrEmpty"/>
    /// <summary>
    /// Extracts multiple substrings between two substrings. If no matches are found, a <see cref="SubstringException"/> is thrown.
    /// </summary>
    /// <exception cref="SubstringException">Thrown if no matches are found</exception>
    /// <returns>Returns an array of substrings that match the pattern or throws a <see cref="SubstringException"/> if no matches are found.</returns>
    public static string[] SubstringsEx(this string self, string left, string right,
        int startIndex = 0, StringComparison comparison = StringComparison.Ordinal, int limit = 0)
    {
        var result = SubstringsOrEmpty(self, left, right, startIndex, comparison, limit);
        ThrowHelper.ThrowIf<SubstringException>(result.Length == 0, $"Substrings not found. Left: \"{left}\". Right: \"{right}\".");

        return result;
    }

    /// <summary>
    /// Extracts one substring between two substrings. If no matches are found, returns the fallback value or null by default.
    /// <remarks>
    /// Created for convenience, to write exceptions using the ?? ternary operator.
    /// </remarks>
    /// <example>
    /// str.Between("<tag>","</tag>") ?? throw new Exception("Substring not found");
    /// </example>
    ///
    /// <remarks>
    /// Do not forget about the <see cref="SubstringEx"/> function, which also throws a <see cref="SubstringException"/> if no matches are found.
    /// </remarks>
    /// </summary>
    /// <param name="self">The string to search for substrings</param>
    /// <param name="left">The starting substring</param>
    /// <param name="right">The ending substring</param>
    /// <param name="startIndex">The index to start searching from</param>
    /// <param name="comparison">The string comparison method</param>
    /// <param name="fallback">The value to return if no substring is found</param>
    /// <returns>Returns the substring between the two substrings or the fallback value or null.</returns>
    public static string? Substring(this string self, string left, string right,
        int startIndex = 0, StringComparison comparison = StringComparison.Ordinal, string? fallback = null)
    {
        if (string.IsNullOrEmpty(self) || string.IsNullOrEmpty(left) || string.IsNullOrEmpty(right) ||
            startIndex < 0 || startIndex >= self.Length)
            return fallback;
        // Find the start position of the left substring.
        int leftPosBegin = self.IndexOf(left, startIndex, comparison);
        if (leftPosBegin == -1)
            return fallback;
        // Calculate the end position of the left substring.
        int leftPosEnd = leftPosBegin + left.Length;
        // Find the start position of the right substring.
        int rightPos = self.IndexOf(right, leftPosEnd, comparison);
        return rightPos != -1 ? self.Substring(leftPosEnd, rightPos - leftPosEnd) : fallback;
    }

    /// <inheritdoc cref="Substring"/>
    /// <summary>
    /// Extracts one substring between two substrings. If no matches are found, returns an empty string.
    /// </summary>
    /// <returns>Returns the substring between the two substrings. If no matches are found, returns an empty string.</returns>
    public static string SubstringOrEmpty(this string self, string left, string right,
        int startIndex = 0, StringComparison comparison = StringComparison.Ordinal)
    {
        return Substring(self, left, right, startIndex, comparison, string.Empty) ?? string.Empty;
    }

    /// <inheritdoc cref="Substring"/>
    /// <summary>
    /// Extracts one substring between two substrings. If no matches are found, a <see cref="SubstringException"/> is thrown.
    /// </summary>
    /// <exception cref="SubstringException">Thrown if no matches are found</exception>
    /// <returns>Returns the substring between the two substrings or throws a <see cref="SubstringException"/> if no matches are found.</returns>
    public static string SubstringEx(this string self, string left, string right,
        int startIndex = 0, StringComparison comparison = StringComparison.Ordinal)
    {
        var result = Substring(self, left, right, startIndex, comparison);
        ThrowHelper.ThrowIf<SubstringException>(result == null,
            $"Substring not found. Left: \"{left}\". Right: \"{right}\".");
        return result!;
    }

    /// <inheritdoc cref="Substring"/>
    /// <summary>
    /// Extracts one substring between two substrings, starting the search from the end. If no matches are found, returns the notFoundValue or null by default.
    /// <remarks>
    /// Created for convenience, to write exceptions using the ?? ternary operator.
    /// </remarks>
    /// <example>
    /// str.BetweenLast("<tag>","</tag>") ?? throw new Exception("Substring not found");
    /// </example>
    ///
    /// <remarks>
    /// Do not forget about the <see cref="SubstringLastEx"/> function, which also throws a <see cref="SubstringException"/> if no matches are found.
    /// </remarks>
    /// </summary>
    public static string? SubstringLast(this string self, string right, string left,
        int startIndex = -1, StringComparison comparison = StringComparison.Ordinal,
        string? notFoundValue = null)
    {
        if (string.IsNullOrEmpty(self) || string.IsNullOrEmpty(right) || string.IsNullOrEmpty(left) ||
            startIndex < -1 || startIndex >= self.Length)
            return notFoundValue;
        if (startIndex == -1)
            startIndex = self.Length - 1;
        // Find the start position of the right substring from the end.
        int rightPosBegin = self.LastIndexOf(right, startIndex, comparison);
        if (rightPosBegin == -1 || rightPosBegin == 0) // in reverse search, it makes sense to check for 0
            return notFoundValue;
        // Calculate the start position of the left substring
        int leftPosBegin = self.LastIndexOf(left, rightPosBegin - 1, comparison);
        // If the left end is not found or the right and left substrings are merged, return notFoundValue
        if (leftPosBegin == -1 || rightPosBegin - leftPosBegin == 1)
            return notFoundValue;
        int leftPosEnd = leftPosBegin + left.Length;
        return self.Substring(leftPosEnd, rightPosBegin - leftPosEnd);
    }

    /// <inheritdoc cref="SubstringOrEmpty"/>
    /// <summary>
    /// Extracts one substring between two substrings, starting the search from the end. If no matches are found, returns an empty string.
    /// </summary>
    public static string SubstringLastOrEmpty(this string self, string right, string left,
        int startIndex = -1, StringComparison comparison = StringComparison.Ordinal)
    {
        return SubstringLast(self, right, left, startIndex, comparison, string.Empty) ?? string.Empty;
    }

    /// <inheritdoc cref="SubstringEx"/>
    /// <summary>
    /// Extracts one substring between two substrings, starting the search from the end. If no matches are found, a <see cref="SubstringException"/> is thrown.
    /// </summary>
    public static string SubstringLastEx(this string self, string right, string left,
        int startIndex = -1, StringComparison comparison = StringComparison.Ordinal)
    {
        var result = SubstringLast(self, right, left, startIndex, comparison);
        ThrowHelper.ThrowIf<SubstringException>(result == null,
            $"Substring not found. Right: \"{right}\". Left: \"{left}\".");
        return result!;
    }

    /// <summary>
    /// Checks if a substring exists in the string, ignoring case, using the <see cref="StringComparison.OrdinalIgnoreCase"/> comparison.
    /// </summary>
    /// <param name="self">The string</param>
    /// <param name="value">The substring to search for in the original string</param>
    /// <returns><see langword="true"/> if the substring is found.</returns>
    public static bool ContainsInsensitive(this string self, string value)
    {
        return self.IndexOf(value, StringComparison.OrdinalIgnoreCase) != -1;
    }

    /// <summary>
    /// Remove quotes, if found, around the string.
    /// </summary>
    /// <param name="text">Text with quotes or without quotes</param>
    /// <returns>Text without quotes</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="text"/> is <see langword="null"/></exception>
    public static string RemoveQuotesIfAny(this string text)
    {
        ThrowHelper.ThrowIfNull(text, nameof(text));

        // Check if there are quotes at both ends and have at least two characters
        if (text.Length > 1 && text[0] == '"' && text[text.Length - 1] == '"')
        {
            // Remove quotes at both ends
            return text.Substring(1, text.Length - 2);
        }

        // If no quotes were found, the text is just returned
        return text;
    }

    /// <summary>
    /// Split a string into a list of strings using a specified character.<br/>
    /// Everything inside quotes are ignored.
    /// </summary>
    /// <param name="input">A string to split</param>
    /// <param name="toSplitAt">The character to use to split with</param>
    /// <returns>A List of strings that was delimited by the <paramref name="toSplitAt"/> character</returns>
    public static List<string> SplitStringWithCharNotInsideQuotes(this string input, char toSplitAt)
    {
        List<string> elements = new();

        int lastSplitLocation = 0;
        bool insideQuote = false;

        char[] characters = input.ToCharArray();

        for (int i = 0; i < characters.Length; i++)
        {
            char character = characters[i];
            if (character == '\"')
                insideQuote = !insideQuote;

            // Only split if we are not inside quotes
            if (character == toSplitAt && !insideQuote)
            {
                // We need to split
                int length = i - lastSplitLocation;
                elements.Add(input.Substring(lastSplitLocation, length));

                // Update last split location
                // + 1 so that we do not include the character used to split with next time
                lastSplitLocation = i + 1;
            }
        }

        // Add the last part
        elements.Add(input.Substring(lastSplitLocation, input.Length - lastSplitLocation));

        return elements;
    }

    /// <summary>
    /// Converts the given value to a boolean (or not).
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <param name="defaultValue">The default value to consider (optional).</param>
    /// <returns>The converted boolean.</returns>
    public static bool ToBoolean(this string value, bool defaultValue = false)
    {
        if (!string.IsNullOrEmpty(value) && bool.TryParse(value, out var result))
        {
            return result;
        }

        return defaultValue;
    }

    /// <summary>
    /// Replaces occurrences of specified keys in the string with corresponding values from the provided list of key-value pairs.
    /// </summary>
    /// <param name="str">The original string to clean.</param>
    /// <param name="replacements">A list of key-value pairs for replacements.</param>
    /// <returns>A new string with the specified replacements.</returns>
    public static string ReplaceStringsWithMappings(this string str, List<KeyValuePair<string, string>> replacements)
    {
        ThrowHelper.ThrowIfNull(replacements, nameof(replacements));
        return replacements.Aggregate(str, (current, replacement) => current.Replace(replacement.Key, replacement.Value));
    }

    /// <summary>
    /// Replaces the first occurrence of a substring in a string, ignoring case.
    /// </summary>
    /// <param name="text">The original text where the replacement will occur.</param>
    /// <param name="search">The substring to search for.</param>
    /// <param name="replacement">The string that will replace the matched substring in the input string.
    /// This value is used in the replacement operation whenever an occurrence of the specified substring is found.</param>
    /// <param name="comparisonType">One of the enumeration values that specifies the rules to use in the comparison.</param>
    /// <returns>The modified string with the first occurrence replaced.</returns>
    public static string ReplaceFirst(this string text, string search, string replacement,
        StringComparison comparisonType = StringComparison.InvariantCultureIgnoreCase)
    {
        int pos = text.IndexOf(search, comparisonType);
        if (pos < 0) return text; // Return original text if not found
        return text.Substring(0, pos) + replacement + text.Substring(pos + search.Length);
    }

    /// <summary>
    /// Converts a camel case or pascal case string into a spaced title case string.
    /// This method inserts spaces before each uppercase letter (except the first character)
    /// and converts the resulting string into title case format.
    /// For example, 'camelCase' becomes 'Camel Case' and 'PascalCase' becomes 'Pascal Case'.
    /// </summary>
    /// <param name="input">The input string in camel case or pascal case to be converted.</param>
    /// <returns>A string formatted in title case with spaces separating the words.</returns>
    public static string ToSpacedTitleCase(this string input)
    {
        // Retrieve current culture info to apply title case correctly
        var cultureInfo = Thread.CurrentThread.CurrentCulture;
        var textInfo = cultureInfo.TextInfo;
        // Replace occurrences in the string where lowercase letters are followed by uppercase letters or
        // where an uppercase letter is followed by another uppercase letter followed by a lowercase letter.
        return textInfo.ToTitleCase(Regex.Replace(input,
            "([a-z])([A-Z])", "$1 $2"));
    }

    /// <summary>
    /// Converts a hexadecimal string representation into a byte array.
    /// This method cleans up common prefixes and separators. Padding can be optionally disabled.
    /// </summary>
    /// <param name="hex">The hexadecimal string to convert (supports '0x', '-', and ' ' separators).</param>
    /// <param name="addPadding">If true, an odd-length string will be padded with a leading '0'. Defaults to true.</param>
    /// <returns>A byte array corresponding to the hexadecimal string.</returns>
    public static byte[] FromHex(this string hex, bool addPadding = true)
    {
        if (string.IsNullOrEmpty(hex))
        {
            return Array.Empty<byte>();
        }

        // 1. Clean up common non-hex characters
        hex = hex.Trim()
                 .Replace("0x", "", StringComparison.OrdinalIgnoreCase)
                 .Replace("-", "")
                 .Replace(" ", "");

        // 2. Handle odd length based on the 'addPadding' parameter
        if (addPadding)
        {
            // Pad the start if length is odd and padding is requested
            hex = hex.PadLeftToNearestMultiple(2, '0');
        }
        else if (hex.Length % 2 != 0)
        {
            // Explicitly throw an exception if padding is disabled AND length is odd
            throw ThrowHelper.Argument($"Hex string has an odd length ({hex.Length}) and padding is disabled (addPadding=false). Cannot convert reliably.",
                nameof(hex));
        }

        // 3. Efficient conversion
        int byteCount = hex.Length / 2;
        var rawBytes = new byte[byteCount];

        for (var i = 0; i < byteCount; i++)
        {
            // Convert each two-character hex chunk to a byte, base 16.
            var pair = hex.Substring(i * 2, 2);
            rawBytes[i] = Convert.ToByte(pair, 16);
        }

        return rawBytes;
    }

    /// <summary>
    /// Splits the input string and returns trimmed parts.
    /// </summary>
    /// <param name="input">The string to parse</param>
    /// <param name="separator">The character that separates the elements</param>
    /// <param name="count">The number of elements to return</param>
    /// <returns>The array of the parsed elements.</returns>
    public static string[] GetTrimmedParts(this string input, char separator, int count)
    {
        return input.Split([separator], count).Select(s => s.Trim()).ToArray();
    }

    /// <summary>
    /// Encodes a string to Base64.
    /// </summary>
    /// <param name="plainText">The string to encode</param>
    /// <param name="urlEncoded">Whether the resulting Base64 string should be URL-encoded</param>
    /// <returns>The Base64-encoded string</returns>
    public static string ToBase64(this string plainText, bool urlEncoded = false)
    {
        var plainTextBytes = Encoding.UTF8.GetBytes(plainText);
        return Base64.Encode(plainTextBytes, urlEncoded);
    }

    /// <summary>
    /// Escapes curly braces ({ and }) in a string to prevent formatting errors when using <see cref="string.Format(string, object[])"/> or similar logging mechanisms.
    /// <para>
    /// This replaces every single '{' with '{{' and '}' with '}}'.
    /// </para>
    /// </summary>
    /// <param name="input">The input string to escape.</param>
    /// <returns>The escaped string, or the original string if it is null or empty.</returns>
    public static string EscapeLogBraces(this string input)
    {
        if (string.IsNullOrEmpty(input)) return input;
        return input.Replace("{", "{{").Replace("}", "}}");
    }

    // --- Helpers ---
    /// <summary>
    /// Tries to split a string and returns the value at the specified index.
    /// If an exception occurs, the original value is returned.
    /// </summary>
    /// <param name="value">The string to split.</param>
    /// <param name="returnIndex">The index of the value to return.</param>
    /// <returns>The value at the specified index or the original value if an exception occurs.</returns>
    internal static string TrySpaceSplit(this string value, int returnIndex = 0)
    {
        try
        {
            var array = value.Split(' ');
            if (array.Length - 1 <= returnIndex)
                return value;
            return array[returnIndex];
        }
        catch { return value; }
    }

    /// <summary>
    /// Returns the next whitespace-delimited word without advancing.
    /// </summary>
    /// <param name="text">The text to inspect. Not <see langword="null"/>.</param>
    /// <returns>The word, or an empty string if <paramref name="text"/> has no word.</returns>
    public static string PeekWord(this string text)
    {
        var start = 0;
        while (start < text.Length && char.IsWhiteSpace(text[start])) start++;

        var end = start;
        while (end < text.Length && !char.IsWhiteSpace(text[end])) end++;

        return text.Substring(start, end - start);
    }

    /// <summary>
    /// Skips spaces and tabs starting at <paramref name="index"/>.
    /// </summary>
    /// <param name="text">The text to scan. Not <see langword="null"/>.</param>
    /// <param name="index">The position to start from.</param>
    /// <returns>The index of the first character that is not a space or tab.</returns>
    public static int SkipBlanks(this string text, int index)
    {
        while (index < text.Length && (text[index] == ' ' || text[index] == '\t')) index++;
        return index;
    }

    /// <summary>Skips spaces, tabs, and line breaks.</summary>
    /// <param name="text">The source text.</param>
    /// <param name="pos">The start index.</param>
    /// <returns>The index of the first non-whitespace character.</returns>
    public static int SkipWhitespace(this string text, int pos)
    {
        while (pos < text.Length && char.IsWhiteSpace(text[pos])) pos++;
        return pos;
    }

    /// <summary>Reads a bare word made of letters, digits, and underscores.</summary>
    /// <param name="text">The source text.</param>
    /// <param name="pos">The start index; advanced past the word on success.</param>
    /// <param name="word">The word read, or empty on failure.</param>
    /// <returns><see langword="true"/> if a word was read; otherwise, <see langword="false"/>.</returns>
    public static bool TryReadWord(this string text, ref int pos, out string word)
    {
        pos = SkipWhitespace(text, pos);
        var start = pos;
        while (pos < text.Length && (char.IsLetterOrDigit(text[pos]) || text[pos] == '_')) pos++;

        word = text.Substring(start, pos - start);
        return word.Length > 0;
    }

    /// <summary>Reads a double-quoted string; <c>\"</c> and <c>\\</c> are unescaped.</summary>
    /// <param name="text">The source text.</param>
    /// <param name="pos">The index of the opening quote; advanced past the closing quote.</param>
    /// <param name="keyword">The item keyword, used in the error message.</param>
    /// <returns>The unescaped content.</returns>
    /// <exception cref="FormatException">Thrown when the quote is missing or unclosed.</exception>
    public static string ReadQuoted(this string text, ref int pos, string keyword)
    {
        ThrowHelper.ThrowIfInvalidFormat(pos >= text.Length || text[pos] != '"', $"Expected '\"' after '{keyword}'.");

        var sb = new StringBuilder();
        pos++;
        while (pos < text.Length)
        {
            var c = text[pos++];
            if (c == '\\' && pos < text.Length && (text[pos] == '"' || text[pos] == '\\'))
                sb.Append(text[pos++]);
            else if (c == '"')
                return sb.ToString();
            else
                sb.Append(c);
        }

        throw new FormatException($"Unclosed quote in '{keyword}' item.");
    }

    /// <summary>
    /// Returns the trimmed element at the specified index, or an empty string when the index is out of range or the array is <c>null</c>.
    /// </summary>
    /// <param name="parts">The array to read from; may be <c>null</c>.</param>
    /// <param name="index">The zero-based element index.</param>
    /// <returns>The trimmed element, or <see cref="string.Empty"/> if no element is available at <paramref name="index"/>.</returns>
    /// <remarks>
    /// Null elements are returned as empty strings. The method never throws for out-of-range or negative indexes,
    /// which lets callers read optional parts of a split value without extra bounds checks.
    /// </remarks>
    public static string ElementAtOrEmpty(this string[]? parts, int index)
    {
        if (parts is null || (uint)index >= (uint)parts.Length)
            return string.Empty;

        return parts[index]?.Trim() ?? string.Empty;
    }
    #endregion
}
