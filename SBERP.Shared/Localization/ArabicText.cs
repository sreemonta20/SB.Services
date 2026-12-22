using System.Text;

namespace SBERP.Shared.Localization
{
    /// <summary>
    /// Search normaliser for Arabic and English text. No SQL Server collation folds Arabic vowel marks
    /// or the alef / teh marbuta / alef maqsura variants (tested in the plan, §3.1), so both the stored
    /// SearchText and every search term go through this one function.
    /// </summary>
    public static class ArabicText
    {
        public static string Normalize(string? value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;
            var sb = new StringBuilder(value.Length);
            bool lastWasSpace = false;
            foreach (var ch in value.Trim())
            {
                // Vowel marks (fatha … sukun), superscript alef, tatweel: dropped.
                if (ch is >= '\u064B' and <= '\u0652' || ch == '\u0670' || ch == '\u0640') continue;
                char c = ch switch
                {
                    'أ' or 'إ' or 'آ' or 'ٱ' => 'ا',
                    'ة' => 'ه',
                    'ى' => 'ي',
                    'ؤ' => 'و',
                    'ئ' => 'ي',
                    >= '\u0660' and <= '\u0669' => (char)('0' + (ch - '\u0660')),   // Arabic-Indic digits
                    >= '\u06F0' and <= '\u06F9' => (char)('0' + (ch - '\u06F0')),   // Persian digits
                    _ => char.ToLowerInvariant(ch)
                };
                if (char.IsWhiteSpace(c))
                {
                    if (lastWasSpace) continue;
                    c = ' '; lastWasSpace = true;
                }
                else lastWasSpace = false;
                sb.Append(c);
            }
            return sb.ToString();
        }

        /// <summary>Joins the normalised parts (names in both languages, codes) into one SearchText value.</summary>
        public static string BuildSearchText(int maxLength, params string?[] parts)
        {
            var text = string.Join(" ", parts.Select(Normalize).Where(p => p.Length > 0));
            return text.Length <= maxLength ? text : text[..maxLength];
        }

        /// <summary>Converts Arabic-Indic and Persian digits typed by a user into 0-9; other characters unchanged.</summary>
        public static string? ToWesternDigits(string? value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            var chars = value.ToCharArray();
            for (int i = 0; i < chars.Length; i++)
            {
                var ch = chars[i];
                if (ch is >= '\u0660' and <= '\u0669') chars[i] = (char)('0' + (ch - '\u0660'));
                else if (ch is >= '\u06F0' and <= '\u06F9') chars[i] = (char)('0' + (ch - '\u06F0'));
            }
            return new string(chars);
        }
    }
}
