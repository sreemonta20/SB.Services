using SBERP.Security.Helper;

namespace SBERP.Security.Models.Configuration
{
    /// <summary>
    /// This brief user class is used to send the user data through the <see cref="Token"/> class.
    /// </summary>
    public class User
    {
        public string? Id { get; set; }
        public string? FullName { get; set; }
        /// <summary>Arabic name (optional); the client shows it when the language is Arabic.</summary>
        public string? FullNameAr { get; set; }
        public string? UserName { get; set; }
        public string? Email { get; set; }
        public string? UserRole { get; set; }
        public string? RoleName { get; set; }
        public string? RoleNameAr { get; set; }
        /// <summary>Role name / designation / position from the user profile (shown beside the name).</summary>
        public string? JobTitle { get; set; }
        public string? JobTitleAr { get; set; }
        /// <summary>Interface language saved on the profile: "en" or "ar".</summary>
        public string? PreferredLanguage { get; set; }
        /// <summary>Linked HumanResourcesDB employee, if any: the client shows the employee photo / designation.</summary>
        public string? EmployeeId { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
    }
}
