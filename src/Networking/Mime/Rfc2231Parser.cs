using System.Text;
using System.Text.RegularExpressions;

namespace SilverBullet.Extras;

/// <summary>
/// Decodes RFC 2231 parameters that use continuation, encoding, or both.
/// </summary>
/// <remarks>
/// <list type="bullet">
/// <item>
///    <b>Continuation</b><br/>
///    This is where a single parameter has such a long value that it could
///    be wrapped while in transit. Instead, multiple parameters are used on each line.<br/>
///    <br/>
///    <b>Example</b><br/>
///    From: <c>Content-Type: text/html; boundary="someVeryLongStringHereWhichCouldBeWrappedInTransit"</c><br/>
///    To: <c>Content-Type: text/html; boundary*0="someVeryLongStringHere" boundary*1="WhichCouldBeWrappedInTransit"</c><br/>
/// </item>
/// <item>
///    <b>Encoding</b><br/>
///    Sometimes characters other than ASCII characters are needed in parameters.<br/>
///    The parameter is then given a different name to specify that it is encoded.<br/>
///    <br/>
///    <b>Example</b><br/>
///    From: <c>Content-Disposition attachment; filename="specialCharsÆØÅ"</c><br/>
///    To: <c>Content-Disposition attachment; filename*="ISO-8859-1'en-us'specialCharsC6D8C0"</c><br/>
///    This encoding is almost the same as <see cref="MIMEWordParser"/> encoding, and is used to decode the value.<br/>
/// </item>
/// <item>
///    <b>Continuation and Encoding</b><br/>
///    Both Continuation and Encoding can be used at the same time.<br/>
///    <br/>
///    <b>Example</b><br/>
///    From: <c>Content-Disposition attachment; filename="specialCharsÆØÅWhichIsSoLong"</c><br/>
///    To: <c>Content-Disposition attachment; filename*0*="ISO-8859-1'en-us'specialCharsC6D8C0"; filename*1*="WhichIsSoLong"</c><br/>
///    This could also be encoded as:<br/>
///    To: <c>Content-Disposition attachment; filename*0*="ISO-8859-1'en-us'specialCharsC6D8C0"; filename*1="WhichIsSoLong"</c><br/>
///    Notice that <c>filename*1</c> does not have an <c>*</c> after it - denoting it IS NOT encoded.<br/>
///    There are some rules about this:<br/>
///    <list type="number">
///      <item>The encoding must be mentioned in the first part (filename*0*), which has to be encoded.</item>
///      <item>No other part must specify an encoding, but if encoded it uses the encoding mentioned in the first part.</item>
///      <item>Parts may be encoded or not in any order.</item>
///    </list>
///    <br/>
/// </item>
/// </list>
/// More information and the specification are available in <see href="http://tools.ietf.org/html/rfc2231">RFC 2231</see>.
/// </remarks>
public static class Rfc2231Parser
{
    #region Fields
    private static readonly Regex _parameterMissingSemicolonRegex = new("=\\s*\"(?<value>[^\"]*)\"\\s", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    private static readonly Regex _firstParameterRegex = new(@"^(?<first>[^;\s]+)\s(?<second>[^;\s]+)", RegexOptions.Compiled | RegexOptions.CultureInvariant);
    #endregion

    #region Methods
    /// <summary>
    /// Decodes a string of the form <c>value0; key1=value1; key2=value2</c> into key-value pairs.
    /// Continuation parts are merged into one key and encoded values are decoded.
    /// </summary>
    /// <remarks>
    /// The first value0 will have a key of <c>string.Empty</c>.<br/>
    /// Example:<br/>
    /// <code>
    /// title*0=part1
    /// title*1=part2
    /// </code>
    /// will have key and value of:<br/>
    /// <c>title=decode(part1)decode(part2)</c>
    /// </remarks>
    /// <param name="toDecode">The string to decode.</param>
    /// <returns>A list of decoded key-value pairs.</returns>
    /// <exception cref="ArgumentNullException">If <paramref name="toDecode"/> is <see langword="null"/>.</exception>
    public static List<KeyValuePair<string, string>> Decode(string toDecode)
    {
        ThrowHelper.ThrowIfNull(toDecode, nameof(toDecode));

        // Add semicolons that are missing after quoted parameters.
        toDecode = _parameterMissingSemicolonRegex.Replace(toDecode, "=\"${value}\"; ");

        // Add the semicolon missing after the first value.
        toDecode = _firstParameterRegex.Replace(toDecode, "${first}; ${second}");

        List<string> splitted = toDecode.Trim().SplitStringWithCharNotInsideQuotes(';');

        List<KeyValuePair<string, string>> collection = new(splitted.Count);

        foreach (string part in splitted)
        {
            if (string.IsNullOrWhiteSpace(part))
                continue;

            // A non-empty string always yields 1 or 2 parts with a count limit of 2.
            string[] keyValue = part.Trim().Split('=', 2);
            if (keyValue.Length == 1)
            {
                collection.Add(new KeyValuePair<string, string>(string.Empty, keyValue[0]));
            }
            else
            {
                collection.Add(new KeyValuePair<string, string>(keyValue[0], keyValue[1]));
            }
        }

        return DecodePairs(collection);
    }

    /// <summary>
    /// Decodes the list of key-value pairs into a decoded list of key-value pairs.<br/>
    /// There may be fewer keys in the decoded list, as the values for the lost keys will have been appended
    /// to the new key.
    /// </summary>
    /// <param name="pairs">The pairs to decode.</param>
    /// <returns>A decoded list of pairs.</returns>
    private static List<KeyValuePair<string, string>> DecodePairs(List<KeyValuePair<string, string>> pairs)
    {
        List<KeyValuePair<string, string>> resultPairs = new(pairs.Count);

        int pairsCount = pairs.Count;
        for (int i = 0; i < pairsCount; i++)
        {
            KeyValuePair<string, string> currentPair = pairs[i];
            string key = currentPair.Key;
            string value = currentPair.Value.RemoveQuotesIfAny();

            // Continuation parameter, encoded or not.
            if (key.EndsWith("*0", StringComparison.OrdinalIgnoreCase) || key.EndsWith("*0*", StringComparison.OrdinalIgnoreCase))
            {
                // Null when the first part names no encoding.
                string? encoding = null;

                if (key.EndsWith("*0*", StringComparison.OrdinalIgnoreCase))
                {
                    value = DecodeSingleValue(value, out encoding);
                    key = key.Substring(0, key.Length - 3);
                }
                else
                {
                    key = key.Substring(0, key.Length - 2);
                }

                StringBuilder builder = new();
                builder.Append(value);

                for (int j = i + 1, continuationCount = 1; j < pairsCount; j++, continuationCount++)
                {
                    string jKey = pairs[j].Key;
                    string valueJKey = pairs[j].Value.RemoveQuotesIfAny();

                    string nonEncodedKey = $"{key}*{continuationCount}";
                    string encodedKey = $"{key}*{continuationCount}*";

                    if (string.Equals(jKey, nonEncodedKey, StringComparison.OrdinalIgnoreCase))
                    {
                        builder.Append(valueJKey);
                        i++;
                    }
                    else if (string.Equals(jKey, encodedKey, StringComparison.OrdinalIgnoreCase))
                    {
                        if (encoding != null)
                        {
                            valueJKey = DecodeSingleValue(valueJKey, encoding);
                        }

                        builder.Append(valueJKey);
                        i++;
                    }
                    else
                    {
                        break;
                    }
                }

                resultPairs.Add(new KeyValuePair<string, string>(key, builder.ToString()));
            }
            else if (key.EndsWith("*", StringComparison.OrdinalIgnoreCase))
            {
                key = key.Substring(0, key.Length - 1);

                value = DecodeSingleValue(value, out _);
                resultPairs.Add(new KeyValuePair<string, string>(key, value));
            }
            else
            {
                resultPairs.Add(currentPair);
            }
        }

        return resultPairs;
    }

    /// <summary>
    /// This will decode a single value of the form: <c>ISO-8859-1'en-us'%3D%3DIamHere</c><br/>
    /// Which is basically a <see cref="MIMEWordParser"/> form just using % instead of =<br/>
    /// Notice that the 'en-us' part is not used for anything.<br/>
    /// <br/>
    /// If the single value given is not in the correct form, it will be returned without
    /// being decoded and <paramref name="encodingUsed"/> will be set to <see langword="null"/>.
    /// </summary>
    /// <param name="toDecode">The value to decode.</param>
    /// <param name="encodingUsed">
    /// The encoding used to decode with - it is given back for later use.<br/>
    /// <see langword="null"/> if input was not in the correct form.
    /// </param>
    /// <returns>
    /// The decoded value that corresponds to <paramref name="toDecode"/> or if
    /// <paramref name="toDecode"/> is not in the correct form, it will be non-decoded.
    /// </returns>
    private static string DecodeSingleValue(string toDecode, out string? encodingUsed)
    {
        int firstTickIndex = toDecode.IndexOf('\'');

        if (firstTickIndex == -1)
        {
            DefaultLogger.Logger.Log(LogLevel.Debug,
                "Rfc2231Parser: Value has no encoding part - returning it undecoded.");

            encodingUsed = null;
            return toDecode;
        }

        int lastTickIndex = toDecode.LastIndexOf('\'');

        encodingUsed = toDecode.Substring(0, firstTickIndex);
        string actualValueToDecode = toDecode.Substring(lastTickIndex + 1);

        return DecodeSingleValue(actualValueToDecode, encodingUsed);
    }

    /// <summary>
    /// This will decode a single value of the form: %3D%3DIamHere
    /// Which is basically a <see cref="MIMEWordParser"/> form just using % instead of =
    /// </summary>
    /// <param name="valueToDecode">The value to decode.</param>
    /// <param name="encoding">The encoding used to decode with.</param>
    /// <returns>The decoded value that corresponds to <paramref name="valueToDecode"/>.</returns>
    private static string DecodeSingleValue(string valueToDecode, string encoding)
    {
        // '_' and '?' are literal in RFC 2231 but special in Q-encoding, so escape them.
        string qValue = valueToDecode
            .Replace("%", "=")
            .Replace("_", "=5F")
            .Replace("?", "=3F");

        string preparedValue = $"=?{encoding}?Q?{qValue}?=";
        return MIMEWordParser.Decode(preparedValue);
    }
    #endregion
}
