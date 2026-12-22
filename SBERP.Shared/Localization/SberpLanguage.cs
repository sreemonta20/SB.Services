using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

namespace SBERP.Shared.Localization
{
    /// <summary>
    /// The two interface languages of SBERP. The request language comes from the UI culture that
    /// <see cref="LocalizationExtensions.UseSberpLocalization"/> sets (query <c>ui-culture</c>, cookie
    /// <c>sberp_lang</c>, then <c>Accept-Language</c>). English is the default and the fallback.
    /// </summary>
    public static class SberpLanguage
    {
        public const string English = "en";
        public const string Arabic = "ar";
        public const string CookieName = "sberp_lang";

        /// <summary>"ar" or "en" from <see cref="CultureInfo.CurrentUICulture"/>. Pass it to stored procedures as @Lang.</summary>
        public static string Current => FromCulture(CultureInfo.CurrentUICulture);

        public static bool IsArabic => Current == Arabic;

        /// <summary>
        /// "ar" or "en" for a request. Reads the culture feature, so it also works in middleware that runs
        /// outside UseRequestLocalization (where CurrentUICulture is already restored).
        /// </summary>
        public static string For(HttpContext? context)
        {
            var feature = context?.Features.Get<IRequestCultureFeature>();
            return feature != null ? FromCulture(feature.RequestCulture.UICulture) : Current;
        }

        /// <summary>Normalises any value ("AR", "ar-AE", null …) to "ar" or "en".</summary>
        public static string Normalize(string? language)
            => !string.IsNullOrWhiteSpace(language) && language.Trim().StartsWith(Arabic, StringComparison.OrdinalIgnoreCase)
                ? Arabic : English;

        public static bool IsSupported(string? language)
            => language != null && (language.Equals(English, StringComparison.OrdinalIgnoreCase)
                                    || language.Equals(Arabic, StringComparison.OrdinalIgnoreCase));

        /// <summary>Arabic value when the language is Arabic and the value is not empty; otherwise the English value.</summary>
        public static string? Pick(string? english, string? arabic, string? language = null)
            => Normalize(language ?? Current) == Arabic && !string.IsNullOrWhiteSpace(arabic) ? arabic : english;

        private static string FromCulture(CultureInfo culture)
            => culture.TwoLetterISOLanguageName == Arabic ? Arabic : English;
    }
}
