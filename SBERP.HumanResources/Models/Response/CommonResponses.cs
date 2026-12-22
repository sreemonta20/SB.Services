namespace SBERP.HumanResources.Models.Response
{
    public class DepartmentResponse
    {
        public Guid Id { get; set; }
        public string? DepartmentCode { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public Guid? ParentDepartmentId { get; set; }
        public string? ParentDepartmentName { get; set; }
        public string? ParentDepartmentNameAr { get; set; }
        public Guid CompanyId { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyNameAr { get; set; }
        public Guid? BranchId { get; set; }
        public string? BranchName { get; set; }
        public string? BranchNameAr { get; set; }
        public Guid? HeadEmployeeId { get; set; }
        public string? HeadEmployeeName { get; set; }
        public string? HeadEmployeeNameAr { get; set; }
        public int? EmployeeCount { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class DesignationResponse
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public string? Code { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public int? Grade { get; set; }
        public int? EmployeeCount { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }

    public class HRSettingsResponse
    {
        public Guid Id { get; set; }
        public int AttendanceSource { get; set; }
        public string? AttendanceSourceName { get; set; }
        public int? BiometricProvider { get; set; }
        public string? BiometricProviderName { get; set; }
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
        public bool? IsActive { get; set; }
        public bool? IsHardDelete { get; set; }
    }
}
