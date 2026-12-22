namespace SBERP.Security.Models.Response
{
    public class TokenResponse
    {
        public string? access_token { get; set; }
        public string? refresh_token { get; set; }
        /// <summary>Interface language saved on the profile ("en" | "ar"); the client switches to it after login. Not in the JWT.</summary>
        public string? PreferredLanguage { get; set; }
        /// <summary>Arabic name / job title of the signed-in user (null when not entered).</summary>
        public string? FullNameAr { get; set; }
        public string? JobTitleAr { get; set; }
    }
}
