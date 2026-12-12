using System.Globalization;
using System.Text;

namespace Pharmacy.Application.Features.Herbs;

/// <summary>
/// Normalises Arabic and Latin text before matching. A pharmacist typing "اعشاب" must find "أعشاب",
/// and "زعتر" must match "الزعتر": the search strips diacritics and tatweel, folds the alef and ya
/// forms, folds ta marbuta to ha, and lowercases Latin letters.
/// </summary>
public static class ArabicText
{
    public static string Normalize(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(value.Length);

        foreach (var character in value)
        {
            // Diacritics and the tatweel are decoration; they never change what the word means.
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark || character == '\u0640')
            {
                continue;
            }

            builder.Append(character switch
            {
                'أ' or 'إ' or 'آ' or 'ٱ' => 'ا',
                'ى' => 'ي',
                'ؤ' => 'و',
                'ئ' => 'ي',
                'ة' => 'ه',
                _ => char.ToLowerInvariant(character)
            });
        }

        return builder.ToString().Trim();
    }

    public static bool Contains(string? haystack, string? needle)
    {
        var term = Normalize(needle);

        return term.Length == 0 || Normalize(haystack).Contains(term, StringComparison.Ordinal);
    }
}
