using SBERP.HumanResources.Helper;
using System.ComponentModel.DataAnnotations;

namespace SBERP.HumanResources.Models.Request
{
    public class DepartmentRequest
    {
        public string? ActionName { get; set; }      // Save / Update
        public string? Id { get; set; }
        [Required] public string? DepartmentCode { get; set; }
        [Required] public string? Name { get; set; }
        [LocalizedText(150)] public string? NameAr { get; set; }
        public string? Description { get; set; }
        [LocalizedText(500, MultiLine = true)] public string? DescriptionAr { get; set; }
        public string? ParentDepartmentId { get; set; }
        public string? HeadEmployeeId { get; set; }
        [Required] public string? CompanyId { get; set; }   // Module 0 — required
        public string? BranchId { get; set; }                // Module 0 — optional
        public string? CreateUpdateBy { get; set; }
        public bool? IsActive { get; set; }
    }

    public class DesignationRequest
    {
        public string? ActionName { get; set; }
        public string? Id { get; set; }
        [Required] public string? Name { get; set; }
        [LocalizedText(150)] public string? NameAr { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        [LocalizedText(500, MultiLine = true)] public string? DescriptionAr { get; set; }
        public int? Grade { get; set; }
        public string? CreateUpdateBy { get; set; }
        public bool? IsActive { get; set; }
    }

    public class HRSettingsRequest
    {
        public string? Id { get; set; }
        public int AttendanceSource { get; set; }
        public int? BiometricProvider { get; set; }
        public string? BiometricConnectionString { get; set; }
        public string? BiometricSourceObject { get; set; }
        public string? OfficeStartTime { get; set; }
        public string? OfficeEndTime { get; set; }
        public int? GracePeriodMinutes { get; set; }
        public string? WeeklyOffDays { get; set; }
        public int? AnnualLeaveDays { get; set; }
        public int? SickLeaveDays { get; set; }
        public int? CasualLeaveDays { get; set; }
        public string? AutoProcessTime { get; set; }
        public bool? AutoProcessEnabled { get; set; }
        public string? TimeZoneId { get; set; }
        public string? AttendanceDayCutoffTime { get; set; }
        public int? MinMinutesBetweenInOut { get; set; }
        public int? DuplicatePunchMinutes { get; set; }
        public bool? MobileAttendanceEnabled { get; set; }
        public bool? RequireOfficeNetwork { get; set; }
        public string? CreateUpdateBy { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsHardDelete { get; set; }
    }
}
