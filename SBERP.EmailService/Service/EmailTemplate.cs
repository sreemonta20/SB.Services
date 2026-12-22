namespace SBERP.EmailService.Service
{
    /// <summary>
    /// Language variants of the HTML e-mail templates: "EmailTemplates/x.html" (English, the default)
    /// and "EmailTemplates/x.ar.html" (Arabic, right-to-left). The variant is chosen by the RECIPIENT's
    /// preferred language; a missing variant falls back to the English file (see <see cref="EmailSender.PopulateBody"/>).
    /// </summary>
    public static class EmailTemplate
    {
        /// <summary>"…/name.html" → "…/name.ar.html" when <paramref name="language"/> is Arabic ("ar", "ar-AE" …), else unchanged.</summary>
        public static string ForLanguage(string path, string? language)
        {
            bool arabic = !string.IsNullOrWhiteSpace(language)
                          && language.Trim().StartsWith("ar", StringComparison.OrdinalIgnoreCase);
            if (!arabic || string.IsNullOrEmpty(path)) return path;
            string extension = Path.GetExtension(path);
            string withoutExtension = path[..^extension.Length];
            return withoutExtension.EndsWith(".ar", StringComparison.OrdinalIgnoreCase) ? path : withoutExtension + ".ar" + extension;
        }

        /// <summary>The English file of a language variant: "…/name.ar.html" → "…/name.html".</summary>
        public static string Default(string path)
        {
            string extension = Path.GetExtension(path);
            string withoutExtension = path[..^extension.Length];
            return withoutExtension.EndsWith(".ar", StringComparison.OrdinalIgnoreCase)
                ? withoutExtension[..^3] + extension
                : path;
        }
    }
}
