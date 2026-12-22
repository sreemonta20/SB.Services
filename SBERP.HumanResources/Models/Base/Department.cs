using System.ComponentModel.DataAnnotations;

namespace SBERP.HumanResources.Models.Base
{
    /// <summary>
    /// Top-level org unit. Supports self-referencing parent for sub-departments
    /// (e.g. Engineering → Platform → Identity). HeadEmployeeId points to the
    /// department head — nullable because seed data can't reference an employee
    /// that doesn't exist yet.
    ///
    /// <para><b>CompanyId</b> / <b>BranchId</b> are real FKs into Company /
    /// Branch (Module 0) — those tables live in this same HumanResourcesDB,
    /// so unlike Employee.AppUserId (a soft reference into SecurityDB, a
    /// genuinely separate microservice) these get normal EF navigation.</para>
    /// </summary>
    public class Department
    {
        [Key] public Guid Id { get; set; }
        public string? DepartmentCode { get; set; }   // unique short code, e.g. ENG
        public string? Name { get; set; }
        [MaxLength(150)] public string? NameAr { get; set; }
        public string? Description { get; set; }
        [MaxLength(500)] public string? DescriptionAr { get; set; }
        public Guid? ParentDepartmentId { get; set; } // null for top-level
        public Guid? HeadEmployeeId { get; set; }     // department head — nullable

        // === Organization (Module 0) — real FK, same DB ===
        public Guid CompanyId { get; set; }
        public Guid? BranchId { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsActive { get; set; }

        public virtual Department? ParentDepartment { get; set; }
        public virtual ICollection<Department>? ChildDepartments { get; set; }
        public virtual ICollection<Employee>? Employees { get; set; }
        public virtual Company? Company { get; set; }
        public virtual Branch? Branch { get; set; }
    }

    public class DepartmentLog
    {
        [Key] public Guid Id { get; set; }
        public Guid DepartmentId { get; set; }
        public string? DepartmentCode { get; set; }
        public string? Name { get; set; }
        public string? NameAr { get; set; }
        public string? Description { get; set; }
        public string? DescriptionAr { get; set; }
        public Guid? ParentDepartmentId { get; set; }
        public Guid? HeadEmployeeId { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? BranchId { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public bool? IsActive { get; set; }
        public string? PerformedUser { get; set; }
        public string? Action { get; set; }
    }
}
