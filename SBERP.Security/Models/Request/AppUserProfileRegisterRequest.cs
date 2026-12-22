using SBERP.Security.Helper;

namespace SBERP.Security.Models.Request
{
    /// <summary>
    /// UserRegisterRequest is extension of  <see cref="UserInfo"/>.
    /// </summary>
    public class AppUserProfileRegisterRequest
    {
        public string? Id { get; set; }
        public string? ActionName { get; set; }
        public string? FullName { get; set; }
        /// <summary>Optional Arabic name (max 200). Null keeps the stored value; "" clears it.</summary>
        public string? FullNameAr { get; set; }
        public string? Address { get; set; }
        public string? Email { get; set; }
        public string? AppUserRoleId { get; set; }
        /// <summary>Role name / designation / position shown beside the name (optional, max 100).</summary>
        public string? JobTitle { get; set; }
        /// <summary>Optional Arabic job title (max 100). Null keeps the stored value; "" clears it.</summary>
        public string? JobTitleAr { get; set; }
        /// <summary>Optional "en" | "ar"; null keeps the stored value (new profiles: "en").</summary>
        public string? PreferredLanguage { get; set; }
        public string? CreateUpdateBy { get; set; }
        public bool? IsActive { get; set; }

        // AppUser fields
        public string? UserName { get; set; }
        public string? Password { get; set; }
        public string? ConfirmPassword { get; set; }
    }
}
