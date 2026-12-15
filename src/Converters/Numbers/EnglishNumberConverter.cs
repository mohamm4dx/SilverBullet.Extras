using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Converts numbers to words in English.
/// Supports standard English numbering (short scale).
/// </summary>
public sealed class EnglishNumberConverter : INumberToWordsConverter
{
    #region Fields
    private static readonly string[] UnitsMap = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"];
    private static readonly string[] TensMap = ["zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"];
    private static readonly string[] ScaleMaps = ["", "thousand", "million", "billion", "trillion", "quadrillion", "quintillion"];
    #endregion

    #region Methods
    /// <inheritdoc/>
    public string Convert(long number)
    {
        if (number == 0) return "zero";

        bool negative = number < 0;

        // Negating long.MinValue overflows, so negate (value + 1) and add one back in unsigned space.
        ulong remaining = negative ? unchecked((ulong)(-(number + 1))) + 1UL : (ulong)number;

        // Groups of three digits, lowest first. A long needs at most 7 groups, which ScaleMaps covers.
        Span<int> segments = stackalloc int[ScaleMaps.Length];
        int highest = -1;

        for (int i = 0; remaining > 0; i++, remaining /= 1000)
        {
            segments[i] = (int)(remaining % 1000);
            if (segments[i] != 0) highest = i;
        }

        var words = new StringBuilder();
        if (negative) words.Append("minus ");

        bool first = true;
        for (int i = highest; i >= 0; i--)
        {
            if (segments[i] == 0) continue;

            if (!first) words.Append(' ');
            first = false;

            AppendSegment(words, segments[i]);
            if (i > 0) words.Append(' ').Append(ScaleMaps[i]);
        }

        return words.ToString();
    }

    /// <summary>
    /// Appends the words for a value from 1 to 999.
    /// </summary>
    /// <param name="words">The builder to append to.</param>
    /// <param name="number">The value to convert. Must be between 1 and 999.</param>
    private static void AppendSegment(StringBuilder words, int number)
    {
        int hundreds = number / 100;
        if (hundreds > 0)
        {
            words.Append(UnitsMap[hundreds]).Append(" hundred");
            number %= 100;
            if (number > 0) words.Append(" and ");
        }

        if (number == 0) return;

        if (number < 20)
        {
            words.Append(UnitsMap[number]);
            return;
        }

        words.Append(TensMap[number / 10]);
        if (number % 10 > 0)
            words.Append('-').Append(UnitsMap[number % 10]);
    }
    #endregion
}
