namespace SilverBullet.Extras;

/// <summary>
/// Converts numbers to words in Persian (Farsi).
/// </summary>
public sealed class PersianNumberConverter : INumberToWordsConverter
{
    #region Fields
    private static readonly string[] Yekan = { "صفر", "یک", "دو", "سه", "چهار", "پنج", "شش", "هفت", "هشت", "نه" };
    private static readonly string[] Dahgan = { "", "ده", "بیست", "سی", "چهل", "پنجاه", "شصت", "هفتاد", "هشتاد", "نود" };
    private static readonly string[] DahganSpecial = { "ده", "یازده", "دوازده", "سیزده", "چهارده", "پانزده", "شانزده", "هفده", "هجده", "نوزده" };
    private static readonly string[] Sadgan = { "", "صد", "دویست", "سیصد", "چهارصد", "پانصد", "ششصد", "هفتصد", "هشتصد", "نهصد" };

    // Seven entries cover every 1000-group of a long (up to 10^18 group index 6).
    private static readonly string[] Scale = { "", "هزار", "میلیون", "میلیارد", "تریلیون", "کوادریلیون", "کوینتیلیون" };
    #endregion

    #region Methods
    /// <inheritdoc/>
    public string Convert(long number)
    {
        if (number == 0) return Yekan[0];

        bool negative = number < 0;

        // Negating long.MinValue overflows, so negate (value + 1) and add one back in unsigned space.
        ulong remaining = negative ? unchecked((ulong)(-(number + 1))) + 1UL : (ulong)number;

        var segments = new List<string>(Scale.Length);
        for (int scaleIndex = 0; remaining > 0; scaleIndex++, remaining /= 1000)
        {
            int segment = (int)(remaining % 1000);
            if (segment == 0) continue;

            string text = ProcessUnderThousand(segment);
            if (scaleIndex > 0) text += " " + Scale[scaleIndex];
            segments.Add(text);
        }

        // Segments were collected lowest first; Persian reads highest first.
        segments.Reverse();
        string body = string.Join(" و ", segments);

        return negative ? "منفی " + body : body;
    }

    /// <summary>
    /// Converts a value from 1 to 999 into Persian words.
    /// </summary>
    /// <param name="number">The value to convert. Must be between 1 and 999.</param>
    /// <returns>The Persian words for the value.</returns>
    private static string ProcessUnderThousand(int number)
    {
        var parts = new List<string>(3);

        int hundreds = number / 100;
        if (hundreds > 0)
        {
            parts.Add(Sadgan[hundreds]);
            number %= 100;
        }

        if (number >= 10 && number < 20)
        {
            parts.Add(DahganSpecial[number - 10]);
        }
        else
        {
            int tens = number / 10;
            if (tens > 0)
            {
                parts.Add(Dahgan[tens]);
                number %= 10;
            }
            if (number > 0)
            {
                parts.Add(Yekan[number]);
            }
        }

        return string.Join(" و ", parts);
    }
    #endregion
}
