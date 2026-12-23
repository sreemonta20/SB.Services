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
                // Vowel marks (fatha … sukun, hamza / madda marks), Quranic marks, superscript alef, tatweel,
                // and the invisible direction / joiner marks that copied Arabic text often carries: dropped.
                if (ch is >= '\u064B' and <= '\u065F' || ch is >= '\u0610' and <= '\u061A' || ch is >= '\u06D6' and <= '\u06ED'
                    || ch == '\u0670' || ch == '\u0640' || ch == '\u061C' || ch == '\uFEFF'
                    || ch is >= '\u200B' and <= '\u200F' || ch is >= '\u202A' and <= '\u202E' || ch is >= '\u2066' and <= '\u2069') continue;
                char c = ch switch
                {
                    'أ' or 'إ' or 'آ' or 'ٱ' => 'ا',
                    'ة' => 'ه',
                    'ى' => 'ي',
                    'ی' => 'ي',   // Persian yeh (Persian / some Gulf keyboards)
                    'ک' => 'ك',   // Persian keheh
                    'ؤ' => 'و',
                    'ئ' => 'ي',
                    >= '\u0660' and <= '\u0669' => (char)('0' + (ch - '\u0660')),   // Arabic-Indic digits
                    >= '\u06F0' and <= '\u06F9' => (char)('0' + (ch - '\u06F0')),   // Persian digits
                    _ => char.ToLowerInvariant(ch)
                };
                if (char.IsWhiteSpace(c))
                {
                    // no leading space and one space between words (a dropped mark can sit next to a space)
                    if (lastWasSpace || sb.Length == 0) continue;
                    c = ' '; lastWasSpace = true;
                }
                else lastWasSpace = false;
                sb.Append(c);
            }
            if (lastWasSpace) sb.Length--;   // no trailing space either
            return sb.ToString();
        }

        /// <summary>Joins the normalised parts (names in both languages, codes) into one SearchText value.</summary>
        public static string BuildSearchText(int maxLength, params string?[] parts)
        {
            var text = string.Join(" ", parts.Select(Normalize).Where(p => p.Length > 0));
            if (text.Length <= maxLength) return text;
            // never cut a surrogate pair in half (an emoji or rare letter at the limit)
            int cut = maxLength > 0 && char.IsHighSurrogate(text[maxLength - 1]) ? maxLength - 1 : maxLength;
            return text[..cut];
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
