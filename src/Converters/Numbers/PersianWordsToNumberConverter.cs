namespace SilverBullet.Extras;

/// <summary>
/// Implements the strategy to convert Persian number words (e.g., "صد و بیست و سه")
/// into their corresponding numeric values (long).
/// </summary>
public sealed class PersianWordsToNumberConverter : IWordsToNumberConverter
{
    #region Fields
    private static readonly Dictionary<string, long> NumberTable = new(StringComparer.OrdinalIgnoreCase)
    {
        { "صفر", 0 }, { "یک", 1 }, { "یه", 1 }, // Informal "ye" for one
        { "دو", 2 }, { "سه", 3 }, { "چهار", 4 }, { "پنج", 5 },
        { "شش", 6 }, { "شیش", 6 }, // Informal "shish" for six
        { "هفت", 7 }, { "هشت", 8 }, { "نه", 9 },
        { "ده", 10 }, { "یازده", 11 }, { "دوازده", 12 }, { "سیزده", 13 },
        { "چهارده", 14 }, { "پانزده", 15 }, { "پونزده", 15 }, // Informal spelling of fifteen
        { "شانزده", 16 }, { "شونزده", 16 }, // Informal spelling of sixteen
        { "هفده", 17 }, { "هجده", 18 }, { "نوزده", 19 },
        { "بیست", 20 }, { "سی", 30 }, { "چهل", 40 }, { "پنجاه", 50 },
        { "شصت", 60 }, { "هفتاد", 70 }, { "هشتاد", 80 }, { "نود", 90 },

        // Hundreds
        { "صد", 100 }, { "یکصد", 100 },
        { "دویست", 200 },
        { "سیصد", 300 },
        { "چهارصد", 400 },
        { "پانصد", 500 },
        { "ششصد", 600 },
        { "هفتصد", 700 },
        { "هشتصد", 800 },
        { "نهصد", 900 },

        // Large scales
        { "هزار", 1000 },
        { "میلیون", 1000000 },
        { "میلیارد", 1000000000 },
        // "بیلیون" is mapped to 10^9 (the short-scale "milliard") to match "میلیارد" in common Persian usage.
        { "بیلیون", 1000000000 },
        { "تریلیون", 1000000000000 },
        { "کوادریلیون", 1000000000000000 },
        { "کوینتیلیون", 1000000000000000000 }
    };
    #endregion

    #region Methods
    /// <summary>
    /// Converts the given string of Persian words into a long integer.
    /// Handles common Persian connectives (va) implicitly and supports large numbers.
    /// Unrecognized tokens are ignored.
    /// </summary>
    /// <param name="words">The string representation of the number (e.g., "دو هزار و پانصد").</param>
    /// <returns>The calculated numeric value, or 0 when the input is null, empty, or whitespace.</returns>
    /// <exception cref="OverflowException">The result does not fit in a <see cref="long"/>.</exception>
    public long Convert(string words)
    {
        if (string.IsNullOrWhiteSpace(words))
            return 0;

        var tokens = words.Split([' ', '\t', '\n', '\r', '\u200C'], StringSplitOptions.RemoveEmptyEntries);

        bool isNegative = tokens.Length > 0 && (tokens[0] == "منفی" ||
            string.Equals(tokens[0], "minus", StringComparison.OrdinalIgnoreCase));
        long acc = 0;
        long total = 0;
        foreach (var token in tokens)
        {
            if (!NumberTable.TryGetValue(token, out long n))
                continue;

            if (n >= 1000)
            {
                total = checked(total + (acc == 0 ? 1 : acc) * (isNegative ? -n : n));
                acc = 0;
            }
            else if (n == 100)
            {
                acc = checked((acc == 0 ? 1 : acc) * n);
            }
            else
            {
                acc = checked(acc + n);
            }
        }

        return checked(total + (isNegative ? -acc : acc));
    }
    #endregion
}
