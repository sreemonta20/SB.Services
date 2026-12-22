using SBERP.Security.Models.Response;
using SBERP.Shared.Localization;
using System.Globalization;
using System.Reflection;
using System.Resources;

namespace SBERP.Security.Helper
{
    /// <summary>
    /// English / Arabic texts of the Security service (Resources/Messages.resx and Messages.ar.resx).
    /// The key of a response message is its MessageCode, which is the name of the ConstantSupplier
    /// constant that holds the English text (e.g. AUTH_INVALID_CREDENTIAL_MSG). The services keep
    /// setting <c>Message = ConstantSupplier.X</c>; <see cref="Localize"/> (run for every response by
    /// <see cref="Filter.LocalizeResponseFilter"/>) finds the code of that English text and replaces
    /// the text with the one of the request language.
    /// </summary>
    public static class SecurityText
    {
        private static readonly ResourceManager Resources =
            new("SBERP.Security.Resources.Messages", typeof(SecurityText).Assembly);

        private static readonly CultureInfo ArabicCulture = CultureInfo.GetCultureInfo(SberpLanguage.Arabic);

        /// <summary>English text → code, for every ConstantSupplier constant that has a resx entry.</summary>
        private static readonly Lazy<Dictionary<string, string>> CodeByEnglish = new(() =>
        {
            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (FieldInfo field in typeof(ConstantSupplier).GetFields(BindingFlags.Public | BindingFlags.Static))
            {
                if (!field.IsLiteral || field.FieldType != typeof(string)) continue;
                if (field.GetRawConstantValue() is not string english || english.Length == 0) continue;
                if (HasCode(field.Name))
                    map.TryAdd(english, field.Name);   // same text under two names: the first declared wins
            }
            return map;
        });

        /// <summary>True when the resx has a text for <paramref name="code"/>.</summary>
        public static bool HasCode(string? code)
            => !string.IsNullOrEmpty(code) && Resources.GetString(code, CultureInfo.InvariantCulture) != null;

        /// <summary>The code of an English ConstantSupplier text, or null for any other text.</summary>
        public static string? CodeFor(string? englishText)
            => englishText != null && CodeByEnglish.Value.TryGetValue(englishText, out var code) ? code : null;

        /// <summary>
        /// Text of <paramref name="code"/> in <paramref name="language"/> ("ar"/"en"; null = the request's UI
        /// language). Arabic falls back to English when the Arabic entry is missing; an unknown code is
        /// returned as is. Placeholders are filled with the invariant culture (Western digits).
        /// </summary>
        public static string Get(string code, string? language = null, params object?[]? args)
        {
            bool arabic = SberpLanguage.Normalize(language ?? SberpLanguage.Current) == SberpLanguage.Arabic;
            string? text = Resources.GetString(code, arabic ? ArabicCulture : CultureInfo.InvariantCulture)
                           ?? Resources.GetString(code, CultureInfo.InvariantCulture);
            if (text == null) return code;
            return args is { Length: > 0 } ? string.Format(CultureInfo.InvariantCulture, text, args) : text;
        }

        /// <summary>
        /// Sets <see cref="DataResponse.MessageCode"/> (from the English Message when the service did not set
        /// it) and turns <see cref="DataResponse.Message"/> into the text of the request language.
        /// A text with placeholders but no <see cref="DataResponse.MessageArgs"/> keeps the service's own text.
        /// </summary>
        public static void Localize(DataResponse? response, string? language = null)
        {
            if (response == null) return;
            if (string.IsNullOrEmpty(response.MessageCode))
                response.MessageCode = CodeFor(response.Message);
            if (!HasCode(response.MessageCode)) return;

            string template = Resources.GetString(response.MessageCode!, CultureInfo.InvariantCulture)!;
            bool needsArgs = template.Contains("{0", StringComparison.Ordinal);
            if (needsArgs && response.MessageArgs is not { Length: > 0 }) return;
            response.Message = Get(response.MessageCode!, language, response.MessageArgs);
        }

        /// <summary>Response with a code; Message is the English text (localized on the way out).</summary>
        public static DataResponse Response(bool success, string code, Enum.EnumResponseType type, int responseCode,
            object? result = null, params object?[]? args) => new()
        {
            Success = success,
            MessageCode = code,
            MessageArgs = args is { Length: > 0 } ? args : null,
            Message = Get(code, SberpLanguage.English, args),
            MessageType = type,
            ResponseCode = responseCode,
            Result = result
        };
    }
}
