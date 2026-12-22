namespace SBERP.Security.Models.Request
{
    /// <summary>Body of PUT api/v1/User/updatePreferredLanguage: { "Language": "ar" }.</summary>
    public class PreferredLanguageRequest
    {
        /// <summary>"en" or "ar" (case-insensitive).</summary>
        public string? Language { get; set; }
    }
}
