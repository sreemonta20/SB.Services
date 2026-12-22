namespace SBERP.Shared.Localization
{
    /// <summary>
    /// Messages written by SBERP.Shared itself (exception middleware, permission filter, token checks).
    /// Each has a stable MessageCode that the clients can rely on, and English / Arabic text.
    /// Service-specific messages live in each service's Resources/Messages*.resx.
    /// </summary>
    public static class SharedText
    {
        public const string UnexpectedError = "GLOBAL_ERR_UNEXPECTED";
        public const string PermissionDenied = "GLOBAL_ERR_PERMISSION_DENIED";
        public const string Unauthorized = "GLOBAL_ERR_UNAUTHORIZED";
        public const string ValidationFailed = "GLOBAL_ERR_VALIDATION";

        private static readonly Dictionary<string, (string En, string Ar)> Texts = new()
        {
            [UnexpectedError] = ("An unexpected error occurred. Please try again or contact the administrator.",
                                 "حدث خطأ غير متوقع. يرجى المحاولة مرة أخرى أو التواصل مع مسؤول النظام."),
            [PermissionDenied] = ("You do not have permission to do this.",
                                  "ليست لديك صلاحية للقيام بهذا الإجراء."),
            [Unauthorized] = ("Your session has expired. Please sign in again.",
                              "انتهت صلاحية الجلسة. يرجى تسجيل الدخول مرة أخرى."),
            [ValidationFailed] = ("Some fields are not valid. Please check the form and try again.",
                                  "بعض الحقول غير صحيحة. يرجى مراجعة النموذج والمحاولة مرة أخرى."),
        };

        /// <summary>Text for a code in the given language ("ar"/"en"; null = current UI culture).</summary>
        public static string Get(string code, string? language = null)
        {
            if (!Texts.TryGetValue(code, out var t)) return code;
            return SberpLanguage.Normalize(language ?? SberpLanguage.Current) == SberpLanguage.Arabic ? t.Ar : t.En;
        }
    }
}
