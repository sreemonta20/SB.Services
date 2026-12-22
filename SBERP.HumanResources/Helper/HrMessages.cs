using SBERP.Shared.Localization;
using System.Collections;
using System.Globalization;
using System.Resources;

namespace SBERP.HumanResources.Helper
{
    /// <summary>
    /// English / Arabic text of the HR API messages. The text lives in Resources/Messages.resx (English)
    /// and Resources/Messages.ar.resx (Arabic); the key is the stable MessageCode, the same name as the
    /// ConstantSupplier constant (e.g. CYCLE_NOT_FOUND). The constants keep their English text, so logs,
    /// stored reasons and old callers are unchanged: <see cref="Resolve"/> finds the code of a constant's
    /// English text (or accepts the code itself) and returns the text in the request language.
    /// </summary>
    public static class HrMessages
    {
        private static readonly ResourceManager Rm =
            new("SBERP.HumanResources.Resources.Messages", typeof(HrMessages).Assembly);

        private static readonly CultureInfo ArabicCulture = new(SberpLanguage.Arabic);

        private static readonly Lazy<(Dictionary<string, string> byCode, Dictionary<string, string> byText)> English = new(() =>
        {
            var byCode = new Dictionary<string, string>(StringComparer.Ordinal);
            var byText = new Dictionary<string, string>(StringComparer.Ordinal);
            var set = Rm.GetResourceSet(CultureInfo.InvariantCulture, true, true);
            if (set != null)
                foreach (DictionaryEntry e in set)
                {
                    if (e.Key is not string key || e.Value is not string text) continue;
                    byCode[key] = text;
                    byText.TryAdd(text, key);   // two codes with the same English text: the first one wins
                }
            return (byCode, byText);
        });

        /// <summary>True when <paramref name="code"/> is an HR message code (a key of Messages.resx).</summary>
        public static bool IsCode(string? code) => code != null && English.Value.byCode.ContainsKey(code);

        /// <summary>All HR message codes (keys of Messages.resx).</summary>
        public static IReadOnlyCollection<string> Codes => English.Value.byCode.Keys;

        /// <summary>
        /// Code and localized text for a message code, a constant's English text or a shared GLOBAL_* code.
        /// Anything else (free text) is returned unchanged with no code.
        /// </summary>
        public static (string? code, string? text) Resolve(string? codeOrText, string? language = null)
        {
            if (string.IsNullOrEmpty(codeOrText)) return (null, codeOrText);
            if (codeOrText.StartsWith("GLOBAL_", StringComparison.Ordinal))
            {
                var shared = SharedText.Get(codeOrText, language);
                if (!ReferenceEquals(shared, codeOrText) && shared != codeOrText) return (codeOrText, shared);
            }
            int bar = codeOrText.IndexOf(ArgSeparator);
            if (bar > 0 && IsCode(codeOrText[..bar]))
            {
                var packedCode = codeOrText[..bar];
                return (packedCode, Format(packedCode, language, codeOrText[(bar + 1)..].Split(ArgSeparator)));
            }
            string? code = IsCode(codeOrText) ? codeOrText
                         : English.Value.byText.TryGetValue(codeOrText, out var c) ? c : null;
            return code == null ? (null, codeOrText) : (code, Text(code, language));
        }

        private const char ArgSeparator = '|';

        /// <summary>
        /// A code with its {0}… values, as one string that Utilities.Ok/Warn accept ("PAYROLL_PROCESSED|12").
        /// Used for SP messages that carry counts (MessageArgs column, values separated by '|').
        /// </summary>
        public static string Pack(string code, string? args)
            => string.IsNullOrEmpty(args) ? code : code + ArgSeparator + args;

        /// <summary>Text of a code in the given language ("ar"/"en"; null = the request language). Unknown code: the code.</summary>
        public static string Text(string code, string? language = null)
        {
            var lang = SberpLanguage.Normalize(language ?? SberpLanguage.Current);
            string? text = lang == SberpLanguage.Arabic ? Rm.GetString(code, ArabicCulture) : null;
            if (string.IsNullOrEmpty(text)) English.Value.byCode.TryGetValue(code, out text);
            return string.IsNullOrEmpty(text) ? code : text;
        }

        /// <summary>Text of a code with {0}… placeholders filled (numbers formatted with the invariant culture).</summary>
        public static string Format(string code, string? language, params object?[] args)
            => string.Format(CultureInfo.InvariantCulture, Text(code, language), args);
    }
}
