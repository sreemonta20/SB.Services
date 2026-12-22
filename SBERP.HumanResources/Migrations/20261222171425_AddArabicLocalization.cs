using System;
using System.Linq;
using Microsoft.EntityFrameworkCore.Migrations;
using SBERP.HumanResources.Persistence;

#nullable disable

namespace SBERP.HumanResources.Migrations
{
    /// <inheritdoc />
    public partial class AddArabicLocalization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "ShiftsLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "Shifts",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Shifts",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "SeparationTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "SeparationStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "ReviewStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "RequisitionStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "RegularizationTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "RegularizationStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "RatingItemTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "PunchStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "PunchSources",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "PositionStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TitleAr",
                table: "PositionsLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "Positions",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TitleAr",
                table: "Positions",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "PayrollRunStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "PayComponentTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "PayComponentsLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "PayComponents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "PayComponents",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "OvertimeStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "OnboardingTaskStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "OnboardingStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "OfferStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "MaritalStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "LoanStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "LeaveTypesLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "LeaveTypes",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "LeaveTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "LeaveTransactionTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "LeavePolicies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "LeaveApplicationStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "JobPostingStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "JobGradesLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "JobGrades",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "JobGrades",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "InterviewModes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "HolidayTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "HolidayDates",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "HolidayCalendarsLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "HolidayCalendars",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "HolidayCalendars",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "GoalStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Genders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "EmploymentTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "EmploymentStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullNameAr",
                table: "EmployeesLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FirstNameAr",
                table: "Employees",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullNameAr",
                table: "Employees",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastNameAr",
                table: "Employees",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MiddleNameAr",
                table: "Employees",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SearchText",
                table: "Employees",
                type: "nvarchar(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "DesignationsLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "DesignationsLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "Designations",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Designations",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "DepartmentsLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "DepartmentsLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "Departments",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Departments",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "CostCentersLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "CostCenters",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "CostCenters",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "CompetenciesLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DescriptionAr",
                table: "Competencies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Competencies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultLanguage",
                table: "CompaniesLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LegalNameAr",
                table: "CompaniesLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "CompaniesLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DefaultLanguage",
                table: "Companies",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "en");

            migrationBuilder.AddColumn<string>(
                name: "LegalNameAr",
                table: "Companies",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Companies",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "ClearanceStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "ClearanceDepartments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "BranchesLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "Branches",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "BloodGroups",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "BiometricTypes",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "BiometricRegistrationStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "AttendanceZonesLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "AttendanceZones",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "AttendanceDevicesLog",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "AttendanceDevices",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "AppraisalCycleStatuses",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "ApplicationStages",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ApplicationStages",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "تم التقديم");

            migrationBuilder.UpdateData(
                table: "ApplicationStages",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "الفرز");

            migrationBuilder.UpdateData(
                table: "ApplicationStages",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "القائمة المختصرة");

            migrationBuilder.UpdateData(
                table: "ApplicationStages",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "المقابلة");

            migrationBuilder.UpdateData(
                table: "ApplicationStages",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "العرض الوظيفي");

            migrationBuilder.UpdateData(
                table: "ApplicationStages",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameAr",
                value: "تم التعيين");

            migrationBuilder.UpdateData(
                table: "ApplicationStages",
                keyColumn: "Id",
                keyValue: 7,
                column: "NameAr",
                value: "مرفوض");

            migrationBuilder.UpdateData(
                table: "ApplicationStages",
                keyColumn: "Id",
                keyValue: 8,
                column: "NameAr",
                value: "منسحب");

            migrationBuilder.UpdateData(
                table: "AppraisalCycleStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "مسودة");

            migrationBuilder.UpdateData(
                table: "AppraisalCycleStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "نشط");

            migrationBuilder.UpdateData(
                table: "AppraisalCycleStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "مغلق");


            migrationBuilder.UpdateData(
                table: "BiometricRegistrationStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "بانتظار التحقق");

            migrationBuilder.UpdateData(
                table: "BiometricRegistrationStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "نشط");

            migrationBuilder.UpdateData(
                table: "BiometricRegistrationStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "ملغى");

            migrationBuilder.UpdateData(
                table: "BiometricTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "بصمة الإصبع");

            migrationBuilder.UpdateData(
                table: "BiometricTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "بصمة الوجه");

            migrationBuilder.UpdateData(
                table: "BloodGroups",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "A+");

            migrationBuilder.UpdateData(
                table: "BloodGroups",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "A-");

            migrationBuilder.UpdateData(
                table: "BloodGroups",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "B+");

            migrationBuilder.UpdateData(
                table: "BloodGroups",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "B-");

            migrationBuilder.UpdateData(
                table: "BloodGroups",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "AB+");

            migrationBuilder.UpdateData(
                table: "BloodGroups",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameAr",
                value: "AB-");

            migrationBuilder.UpdateData(
                table: "BloodGroups",
                keyColumn: "Id",
                keyValue: 7,
                column: "NameAr",
                value: "O+");

            migrationBuilder.UpdateData(
                table: "BloodGroups",
                keyColumn: "Id",
                keyValue: 8,
                column: "NameAr",
                value: "O-");


            migrationBuilder.UpdateData(
                table: "ClearanceDepartments",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "تقنية المعلومات / الأنظمة");

            migrationBuilder.UpdateData(
                table: "ClearanceDepartments",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "المالية / الحسابات");

            migrationBuilder.UpdateData(
                table: "ClearanceDepartments",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "ClearanceDepartments",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "الإدارة / المرافق");

            migrationBuilder.UpdateData(
                table: "ClearanceDepartments",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "المدير المباشر");

            migrationBuilder.UpdateData(
                table: "ClearanceStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "قيد الانتظار");

            migrationBuilder.UpdateData(
                table: "ClearanceStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "تم إخلاء الطرف");

            migrationBuilder.UpdateData(
                table: "ClearanceStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "موقوف");


            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "نشط");

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "في إجازة");

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "موقوف عن العمل");

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "مستقيل");

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "منتهية خدمته");

            migrationBuilder.UpdateData(
                table: "EmploymentStatuses",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameAr",
                value: "متقاعد");

            migrationBuilder.UpdateData(
                table: "EmploymentTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "دوام كامل");

            migrationBuilder.UpdateData(
                table: "EmploymentTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "دوام جزئي");

            migrationBuilder.UpdateData(
                table: "EmploymentTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "عقد");

            migrationBuilder.UpdateData(
                table: "EmploymentTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "متدرب");

            migrationBuilder.UpdateData(
                table: "EmploymentTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "مستشار");

            migrationBuilder.UpdateData(
                table: "EmploymentTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameAr",
                value: "فترة تجربة");

            migrationBuilder.UpdateData(
                table: "Genders",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "ذكر");

            migrationBuilder.UpdateData(
                table: "Genders",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "أنثى");

            migrationBuilder.UpdateData(
                table: "Genders",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "آخر");

            migrationBuilder.UpdateData(
                table: "GoalStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "مسودة");

            migrationBuilder.UpdateData(
                table: "GoalStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "نشط");

            migrationBuilder.UpdateData(
                table: "GoalStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "مكتمل");

            migrationBuilder.UpdateData(
                table: "GoalStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "ملغى");


            migrationBuilder.UpdateData(
                table: "HolidayTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "عطلة رسمية");

            migrationBuilder.UpdateData(
                table: "HolidayTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "دينية");

            migrationBuilder.UpdateData(
                table: "HolidayTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "وطنية");

            migrationBuilder.UpdateData(
                table: "HolidayTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "عطلة الشركة");

            migrationBuilder.UpdateData(
                table: "HolidayTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "اختيارية / مقيدة");

            migrationBuilder.UpdateData(
                table: "InterviewModes",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "حضوري");

            migrationBuilder.UpdateData(
                table: "InterviewModes",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "مكالمة فيديو");

            migrationBuilder.UpdateData(
                table: "InterviewModes",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "هاتفي");

            migrationBuilder.UpdateData(
                table: "InterviewModes",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "اختبار تقييم");


            migrationBuilder.UpdateData(
                table: "JobPostingStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "مسودة");

            migrationBuilder.UpdateData(
                table: "JobPostingStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "منشور");

            migrationBuilder.UpdateData(
                table: "JobPostingStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "متوقف مؤقتًا");

            migrationBuilder.UpdateData(
                table: "JobPostingStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "مغلق");

            migrationBuilder.UpdateData(
                table: "JobPostingStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "ملغى");

            migrationBuilder.UpdateData(
                table: "LeaveApplicationStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "قيد الانتظار");

            migrationBuilder.UpdateData(
                table: "LeaveApplicationStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "معتمد");

            migrationBuilder.UpdateData(
                table: "LeaveApplicationStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "مرفوض");

            migrationBuilder.UpdateData(
                table: "LeaveApplicationStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "ملغى");

            migrationBuilder.UpdateData(
                table: "LeaveApplicationStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "مسحوب");

            migrationBuilder.UpdateData(
                table: "LeaveTransactionTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "رصيد سنوي ممنوح");

            migrationBuilder.UpdateData(
                table: "LeaveTransactionTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "استحقاق شهري");

            migrationBuilder.UpdateData(
                table: "LeaveTransactionTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "ترحيل الرصيد");

            migrationBuilder.UpdateData(
                table: "LeaveTransactionTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "خصم (إجازة معتمدة)");

            migrationBuilder.UpdateData(
                table: "LeaveTransactionTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "عكس (إجازة ملغاة)");

            migrationBuilder.UpdateData(
                table: "LeaveTransactionTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameAr",
                value: "تعديل يدوي");

            migrationBuilder.UpdateData(
                table: "LeaveTransactionTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "NameAr",
                value: "صرف بدل نقدي");


            migrationBuilder.UpdateData(
                table: "LoanStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "نشط");

            migrationBuilder.UpdateData(
                table: "LoanStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "مغلق");

            migrationBuilder.UpdateData(
                table: "LoanStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "ملغى");

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "أعزب");

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "متزوج");

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "مطلق");

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "أرمل");

            migrationBuilder.UpdateData(
                table: "MaritalStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "منفصل");

            migrationBuilder.UpdateData(
                table: "OfferStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "مسودة");

            migrationBuilder.UpdateData(
                table: "OfferStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "صادر");

            migrationBuilder.UpdateData(
                table: "OfferStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "مقبول");

            migrationBuilder.UpdateData(
                table: "OfferStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "مرفوض");

            migrationBuilder.UpdateData(
                table: "OfferStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "منتهي الصلاحية");

            migrationBuilder.UpdateData(
                table: "OfferStatuses",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameAr",
                value: "مسحوب");

            migrationBuilder.UpdateData(
                table: "OnboardingStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "بدأت");

            migrationBuilder.UpdateData(
                table: "OnboardingStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "قيد التنفيذ");

            migrationBuilder.UpdateData(
                table: "OnboardingStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "مكتمل");

            migrationBuilder.UpdateData(
                table: "OnboardingStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "ملغى");

            migrationBuilder.UpdateData(
                table: "OnboardingTaskStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "قيد الانتظار");

            migrationBuilder.UpdateData(
                table: "OnboardingTaskStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "قيد التنفيذ");

            migrationBuilder.UpdateData(
                table: "OnboardingTaskStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "منجز");

            migrationBuilder.UpdateData(
                table: "OnboardingTaskStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "غير منطبق");

            migrationBuilder.UpdateData(
                table: "OvertimeStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "قيد الانتظار");

            migrationBuilder.UpdateData(
                table: "OvertimeStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "معتمد");

            migrationBuilder.UpdateData(
                table: "OvertimeStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "مرفوض");

            migrationBuilder.UpdateData(
                table: "OvertimeStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "ملغى");

            migrationBuilder.UpdateData(
                table: "PayComponentTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "استحقاق");

            migrationBuilder.UpdateData(
                table: "PayComponentTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "استقطاع");


            migrationBuilder.UpdateData(
                table: "PayrollRunStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "مسودة");

            migrationBuilder.UpdateData(
                table: "PayrollRunStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "تمت المعالجة");

            migrationBuilder.UpdateData(
                table: "PayrollRunStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "معتمد");

            migrationBuilder.UpdateData(
                table: "PayrollRunStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "مدفوع");

            migrationBuilder.UpdateData(
                table: "PayrollRunStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "ملغى");

            migrationBuilder.UpdateData(
                table: "PositionStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "مسودة");

            migrationBuilder.UpdateData(
                table: "PositionStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "شاغرة");

            migrationBuilder.UpdateData(
                table: "PositionStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "مشغولة");

            migrationBuilder.UpdateData(
                table: "PositionStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "معلقة");

            migrationBuilder.UpdateData(
                table: "PositionStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "مغلقة");


            migrationBuilder.UpdateData(
                table: "PunchSources",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "تطبيق الجوال");

            migrationBuilder.UpdateData(
                table: "PunchSources",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "جهاز الباب");

            migrationBuilder.UpdateData(
                table: "PunchSources",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "يدوي");

            migrationBuilder.UpdateData(
                table: "PunchStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "مقبول");

            migrationBuilder.UpdateData(
                table: "PunchStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "مكرر");

            migrationBuilder.UpdateData(
                table: "PunchStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "مرفوض");

            migrationBuilder.UpdateData(
                table: "RatingItemTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "هدف");

            migrationBuilder.UpdateData(
                table: "RatingItemTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "جدارة");

            migrationBuilder.UpdateData(
                table: "RegularizationStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "قيد الانتظار");

            migrationBuilder.UpdateData(
                table: "RegularizationStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "معتمد");

            migrationBuilder.UpdateData(
                table: "RegularizationStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "مرفوض");

            migrationBuilder.UpdateData(
                table: "RegularizationStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "ملغى");

            migrationBuilder.UpdateData(
                table: "RegularizationTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "عدم تسجيل الحضور");

            migrationBuilder.UpdateData(
                table: "RegularizationTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "عدم تسجيل الانصراف");

            migrationBuilder.UpdateData(
                table: "RegularizationTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "وقت بصمة خاطئ");

            migrationBuilder.UpdateData(
                table: "RegularizationTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "نسيان التسجيل");

            migrationBuilder.UpdateData(
                table: "RegularizationTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "مهمة عمل / عمل ميداني");

            migrationBuilder.UpdateData(
                table: "RequisitionStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "مسودة");

            migrationBuilder.UpdateData(
                table: "RequisitionStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "بانتظار الاعتماد");

            migrationBuilder.UpdateData(
                table: "RequisitionStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "معتمد");

            migrationBuilder.UpdateData(
                table: "RequisitionStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "مرفوض");

            migrationBuilder.UpdateData(
                table: "RequisitionStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "معلق");

            migrationBuilder.UpdateData(
                table: "RequisitionStatuses",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameAr",
                value: "مغلق");

            migrationBuilder.UpdateData(
                table: "RequisitionStatuses",
                keyColumn: "Id",
                keyValue: 7,
                column: "NameAr",
                value: "تم شغل الوظيفة");

            migrationBuilder.UpdateData(
                table: "ReviewStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "لم يبدأ");

            migrationBuilder.UpdateData(
                table: "ReviewStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "التقييم الذاتي");

            migrationBuilder.UpdateData(
                table: "ReviewStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "تقييم المدير");

            migrationBuilder.UpdateData(
                table: "ReviewStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "مكتمل");

            migrationBuilder.UpdateData(
                table: "ReviewStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "تم الاطلاع");

            migrationBuilder.UpdateData(
                table: "SeparationStatuses",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "مسودة");

            migrationBuilder.UpdateData(
                table: "SeparationStatuses",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "بانتظار الاعتماد");

            migrationBuilder.UpdateData(
                table: "SeparationStatuses",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "معتمد");

            migrationBuilder.UpdateData(
                table: "SeparationStatuses",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "قيد إخلاء الطرف");

            migrationBuilder.UpdateData(
                table: "SeparationStatuses",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "تمت التسوية");

            migrationBuilder.UpdateData(
                table: "SeparationStatuses",
                keyColumn: "Id",
                keyValue: 6,
                column: "NameAr",
                value: "مكتمل");

            migrationBuilder.UpdateData(
                table: "SeparationStatuses",
                keyColumn: "Id",
                keyValue: 7,
                column: "NameAr",
                value: "ملغى");

            migrationBuilder.UpdateData(
                table: "SeparationTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "NameAr",
                value: "استقالة");

            migrationBuilder.UpdateData(
                table: "SeparationTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "NameAr",
                value: "إنهاء خدمة");

            migrationBuilder.UpdateData(
                table: "SeparationTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "NameAr",
                value: "تقاعد");

            migrationBuilder.UpdateData(
                table: "SeparationTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "NameAr",
                value: "انتهاء العقد");

            migrationBuilder.UpdateData(
                table: "SeparationTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "NameAr",
                value: "وفاة");


            // ---- Category B: customer-editable seed rows ----
            // EF's generated UpdateData for these rows was removed on purpose: it writes unconditionally.
            // Below, each Arabic column is filled only while it is NULL (one UPDATE, so one audit row, per seeded row),
            // and the weekend only while it still holds the old seed, so a customer's own text or weekend is never overwritten.
            foreach (var row in CategoryBArabic.GroupBy(x => (x.Table, x.IdColumn, x.Id)))
            {
                var set = string.Join(", ", row.Select(c => $"[{c.Column}] = COALESCE([{c.Column}], N'{c.Arabic.Replace("'", "''")}')"));
                var anyNull = string.Join(" OR ", row.Select(c => $"[{c.Column}] IS NULL"));
                migrationBuilder.Sql(
                    $"UPDATE dbo.[{row.Key.Table}] SET {set} WHERE [{row.Key.IdColumn}] = '{row.Key.Id}' AND ({anyNull});");
            }

            // Owner decision D8: default weekend Sat–Sun (UAE since 2022). Week-off days use .NET
            // DayOfWeek numbers (0 = Sunday … 6 = Saturday). Only rows still on the old seed change.
            migrationBuilder.Sql(
                "UPDATE dbo.HRSettings SET WeeklyOffDays = N'0,6' " +
                "WHERE Id = 'FEED0001-0000-4000-8000-000000000001' AND WeeklyOffDays = N'5,6';");
            migrationBuilder.Sql(
                "UPDATE dbo.Shifts SET WeekOffDays = N'0,6' " +
                "WHERE Id IN ('05F10000-0000-4000-8000-000000000001', '05F10000-0000-4000-8000-000000000002') AND WeekOffDays = N'5,6';");
            migrationBuilder.Sql(
                "UPDATE dbo.Shifts SET [Description] = N'UAE standard office hours, Sat–Sun weekend' " +
                "WHERE Id = '05F10000-0000-4000-8000-000000000001' AND [Description] = N'UAE standard office hours, Fri–Sat weekend';");

            // SQL objects (functions, stored procedures, triggers) from Persistence/Sql/HumanResourcesDB.sql,
            // applied after the new columns exist (the audit triggers copy them). Keep this call ONLY in the
            // newest migration: when a migration is added, move the call there (see SqlScriptHelper).
            SqlScriptHelper.ApplyAll(migrationBuilder);
        }

        /// <summary>
        /// Arabic text for the seeded, customer-editable rows (plan §5 category B). Draft wording in
        /// Modern Standard Arabic with Western digits (D3), for native review (D7).
        /// </summary>
        private static readonly (string Table, string IdColumn, string Id, string Column, string Arabic)[] CategoryBArabic =
        {
            ("Companies", "Id", "EEB27F7F-F7DB-479B-923F-3BE0AD7A243A", "NameAr", "شركة SBERP الافتراضية"),
            ("Companies", "Id", "EEB27F7F-F7DB-479B-923F-3BE0AD7A243A", "LegalNameAr", "شركة SBERP الافتراضية ذ.م.م"),
            ("Branches", "Id", "7AA06B50-B394-41B9-B17B-A96CD0E18B8B", "NameAr", "المكتب الرئيسي"),

            ("Departments", "Id", "28260DA1-0BB1-4842-A3EC-786F859DC5CA", "NameAr", "الإدارة"),
            ("Departments", "Id", "28260DA1-0BB1-4842-A3EC-786F859DC5CA", "DescriptionAr", "المكتب الإداري والتنفيذي"),
            ("Departments", "Id", "2B3C7610-F979-48F0-881C-44B9F3C93555", "NameAr", "الموارد البشرية"),
            ("Departments", "Id", "2B3C7610-F979-48F0-881C-44B9F3C93555", "DescriptionAr", "عمليات الموظفين وإدارة المواهب"),
            ("Departments", "Id", "1F8FD7EE-C9C4-484B-AEB9-3F81F2C04609", "NameAr", "الهندسة"),
            ("Departments", "Id", "1F8FD7EE-C9C4-484B-AEB9-3F81F2C04609", "DescriptionAr", "هندسة البرمجيات والتطوير"),
            ("Departments", "Id", "729197EE-0A7E-4910-81A1-BE9060A51AE7", "NameAr", "المالية"),
            ("Departments", "Id", "729197EE-0A7E-4910-81A1-BE9060A51AE7", "DescriptionAr", "المحاسبة والرواتب والخزينة"),
            ("Departments", "Id", "5232EA50-7B93-4559-8EB6-DC5F3BD78A09", "NameAr", "العمليات"),
            ("Departments", "Id", "5232EA50-7B93-4559-8EB6-DC5F3BD78A09", "DescriptionAr", "العمليات التشغيلية اليومية"),

            ("Designations", "Id", "4E2E6864-B92C-4224-8BEF-20F7E72DF648", "NameAr", "الرئيس التنفيذي"),
            ("Designations", "Id", "E619D48F-BD89-404F-A406-F466F1B62088", "NameAr", "مدير"),
            ("Designations", "Id", "F46D487D-F446-4E3C-B06F-8263DC854C89", "NameAr", "قائد فريق"),
            ("Designations", "Id", "51DA7CD0-7D22-4C3B-A01E-21E1EAFD27E9", "NameAr", "مهندس أول"),
            ("Designations", "Id", "368C0E9B-E60D-40CF-912C-43744DB1B19F", "NameAr", "مهندس برمجيات"),
            ("Designations", "Id", "60BBB9DB-3A9E-4560-BB0F-C93DBAF9C7DB", "NameAr", "مدير الموارد البشرية"),
            ("Designations", "Id", "82B5F6D0-5403-48D0-8D1C-8EF510762631", "NameAr", "محاسب"),
            ("Designations", "Id", "F2597DAE-B3C6-47BB-B2A1-5CAA5DCFD770", "NameAr", "متدرب"),

            ("JobGrades", "Id", "06AD0001-0000-4000-8000-000000000001", "NameAr", "تنفيذي"),
            ("JobGrades", "Id", "06AD0001-0000-4000-8000-000000000002", "NameAr", "مدير أول"),
            ("JobGrades", "Id", "06AD0001-0000-4000-8000-000000000003", "NameAr", "مدير"),
            ("JobGrades", "Id", "06AD0001-0000-4000-8000-000000000004", "NameAr", "أخصائي أول"),
            ("JobGrades", "Id", "06AD0001-0000-4000-8000-000000000005", "NameAr", "أخصائي"),
            ("JobGrades", "Id", "06AD0001-0000-4000-8000-000000000006", "NameAr", "مساعد"),

            ("CostCenters", "Id", "0CC00001-0000-4000-8000-000000000001", "NameAr", "الشركة والإدارة"),
            ("CostCenters", "Id", "0CC00001-0000-4000-8000-000000000001", "DescriptionAr", "المكتب التنفيذي والموارد البشرية والمالية"),
            ("CostCenters", "Id", "0CC00001-0000-4000-8000-000000000002", "NameAr", "الهندسة"),
            ("CostCenters", "Id", "0CC00001-0000-4000-8000-000000000002", "DescriptionAr", "هندسة المنتجات والبرمجيات"),
            ("CostCenters", "Id", "0CC00001-0000-4000-8000-000000000003", "NameAr", "العمليات"),
            ("CostCenters", "Id", "0CC00001-0000-4000-8000-000000000003", "DescriptionAr", "العمليات التجارية"),

            ("HolidayCalendars", "Id", "0C0A1D00-0000-4000-8000-000000002026", "NameAr", "العطلات الرسمية في الإمارات 2026"),
            ("HolidayCalendars", "Id", "0C0A1D00-0000-4000-8000-000000002026", "DescriptionAr", "تواريخ المناسبات الإسلامية تقديرية حسب رؤية الهلال، ويجب تأكيدها من الإعلان الرسمي."),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000001", "NameAr", "رأس السنة الميلادية"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000002", "NameAr", "عيد الفطر (اليوم الأول)"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000003", "NameAr", "عيد الفطر (اليوم الثاني)"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000004", "NameAr", "عيد الفطر (اليوم الثالث)"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000005", "NameAr", "يوم عرفة"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000006", "NameAr", "عيد الأضحى (اليوم الأول)"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000007", "NameAr", "عيد الأضحى (اليوم الثاني)"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000008", "NameAr", "عيد الأضحى (اليوم الثالث)"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000009", "NameAr", "رأس السنة الهجرية"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000010", "NameAr", "المولد النبوي الشريف"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000011", "NameAr", "يوم الشهيد"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000012", "NameAr", "عيد الاتحاد (اليوم الأول)"),
            ("HolidayDates", "Id", "0D0A1D00-0000-4000-8000-000000000013", "NameAr", "عيد الاتحاد (اليوم الثاني)"),

            ("Positions", "Id", "0B050000-0000-4000-8000-000000000001", "TitleAr", "الرئيس التنفيذي"),
            ("Positions", "Id", "0B050000-0000-4000-8000-000000000002", "TitleAr", "مدير الموارد البشرية"),
            ("Positions", "Id", "0B050000-0000-4000-8000-000000000003", "TitleAr", "مدير الهندسة"),
            ("Positions", "Id", "0B050000-0000-4000-8000-000000000004", "TitleAr", "مهندس برمجيات أول"),
            ("Positions", "Id", "0B050000-0000-4000-8000-000000000005", "TitleAr", "مهندس برمجيات"),
            ("Positions", "Id", "0B050000-0000-4000-8000-000000000006", "TitleAr", "محاسب"),
            ("Positions", "Id", "0B050000-0000-4000-8000-000000000007", "TitleAr", "متدرب موارد بشرية"),

            ("Shifts", "Id", "05F10000-0000-4000-8000-000000000001", "NameAr", "الوردية العامة"),
            ("Shifts", "Id", "05F10000-0000-4000-8000-000000000001", "DescriptionAr", "ساعات العمل المكتبية المعتادة في الإمارات، وعطلة نهاية الأسبوع السبت والأحد"),
            ("Shifts", "Id", "05F10000-0000-4000-8000-000000000002", "NameAr", "وردية رمضان"),
            ("Shifts", "Id", "05F10000-0000-4000-8000-000000000002", "DescriptionAr", "ساعات عمل مخفّضة خلال شهر رمضان (قانون العمل الإماراتي)"),
            ("Shifts", "Id", "05F10000-0000-4000-8000-000000000003", "NameAr", "الوردية الليلية"),
            ("Shifts", "Id", "05F10000-0000-4000-8000-000000000003", "DescriptionAr", "تغطية العمليات الليلية"),

            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000001", "NameAr", "الإجازة السنوية"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000001", "DescriptionAr", "30 يومًا تقويميًا في السنة بعد سنة من الخدمة (الإمارات)"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000002", "NameAr", "الإجازة المرضية"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000002", "DescriptionAr", "يلزم تقديم شهادة طبية"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000003", "NameAr", "الإجازة العارضة"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000003", "DescriptionAr", "غياب شخصي قصير"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000004", "NameAr", "إجازة بدون راتب"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000004", "DescriptionAr", "إجازة دون أجر"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000005", "NameAr", "إجازة الأمومة"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000005", "DescriptionAr", "60 يومًا (قانون العمل الإماراتي)"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000006", "NameAr", "إجازة الأبوة"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000006", "DescriptionAr", "5 أيام عمل (قانون العمل الإماراتي)"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000007", "NameAr", "إجازة الحج"),
            ("LeaveTypes", "Id", "01EA0000-0000-4000-8000-000000000007", "DescriptionAr", "مرة واحدة خلال مدة الخدمة"),

            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000001", "NameAr", "بدل السكن"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000001", "DescriptionAr", "نسبة من الراتب الأساسي"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000002", "NameAr", "بدل المواصلات"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000002", "DescriptionAr", "مبلغ شهري ثابت"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000003", "NameAr", "بدل الهاتف"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000003", "DescriptionAr", "مبلغ شهري ثابت"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000004", "NameAr", "بدلات أخرى"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000004", "DescriptionAr", "نسبة من الراتب الأساسي"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000005", "NameAr", "المعاش التقاعدي (الهيئة العامة للمعاشات) — للمواطنين"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000005", "DescriptionAr", "حصة الموظف، لمواطني الإمارات ودول مجلس التعاون فقط"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000006", "NameAr", "استرداد القرض / السلفة"),
            ("PayComponents", "Id", "0FA10000-0000-4000-8000-000000000006", "DescriptionAr", "يُحتسب من وحدة القروض"),

            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000001", "NameAr", "التواصل"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000001", "DescriptionAr", "الوضوح والإصغاء وإطلاع الأطراف المعنية"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000002", "NameAr", "تحمّل المسؤولية"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000002", "DescriptionAr", "المساءلة والمتابعة حتى الإنجاز"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000003", "NameAr", "العمل الجماعي"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000003", "DescriptionAr", "التعاون ودعم الزملاء"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000004", "NameAr", "الجودة"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000004", "DescriptionAr", "الدقة والاهتمام بالتفاصيل"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000005", "NameAr", "الابتكار"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000005", "DescriptionAr", "المبادرة وتحسين العمليات"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000006", "NameAr", "التركيز على العملاء"),
            ("Competencies", "Id", "0C0E0000-0000-4000-8000-000000000006", "DescriptionAr", "فهم العملاء الداخليين والخارجيين وخدمتهم"),

            ("AttendanceZones", "Id", "0A7E0001-0000-4000-8000-000000000001", "NameAr", "شبكة المكتب المحلية (افتراضي)"),
        };

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Undo the D8 weekend change on rows that still hold the new seed value.
            migrationBuilder.Sql(
                "UPDATE dbo.Shifts SET [Description] = N'UAE standard office hours, Fri–Sat weekend' " +
                "WHERE Id = '05F10000-0000-4000-8000-000000000001' AND [Description] = N'UAE standard office hours, Sat–Sun weekend';");
            migrationBuilder.Sql(
                "UPDATE dbo.Shifts SET WeekOffDays = N'5,6' " +
                "WHERE Id IN ('05F10000-0000-4000-8000-000000000001', '05F10000-0000-4000-8000-000000000002') AND WeekOffDays = N'0,6';");
            migrationBuilder.Sql(
                "UPDATE dbo.HRSettings SET WeeklyOffDays = N'5,6' " +
                "WHERE Id = 'FEED0001-0000-4000-8000-000000000001' AND WeeklyOffDays = N'0,6';");

            // The SQL objects of the previous version are not restored here: re-run
            // 20261028200651_RefreshSqlObjectsDesignationName's script from git if a rollback is needed.
            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "ShiftsLog");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Shifts");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "SeparationTypes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "SeparationStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "ReviewStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "RequisitionStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "RegularizationTypes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "RegularizationStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "RatingItemTypes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "PunchStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "PunchSources");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "PositionStatuses");

            migrationBuilder.DropColumn(
                name: "TitleAr",
                table: "PositionsLog");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "Positions");

            migrationBuilder.DropColumn(
                name: "TitleAr",
                table: "Positions");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "PayrollRunStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "PayComponentTypes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "PayComponentsLog");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "PayComponents");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "PayComponents");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "OvertimeStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "OnboardingTaskStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "OnboardingStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "OfferStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "MaritalStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "LoanStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "LeaveTypesLog");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "LeaveTypes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "LeaveTypes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "LeaveTransactionTypes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "LeavePolicies");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "LeaveApplicationStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "JobPostingStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "JobGradesLog");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "JobGrades");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "JobGrades");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "InterviewModes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "HolidayTypes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "HolidayDates");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "HolidayCalendarsLog");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "HolidayCalendars");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "HolidayCalendars");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "GoalStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Genders");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "EmploymentTypes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "EmploymentStatuses");

            migrationBuilder.DropColumn(
                name: "FullNameAr",
                table: "EmployeesLog");

            migrationBuilder.DropColumn(
                name: "FirstNameAr",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "FullNameAr",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "LastNameAr",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "MiddleNameAr",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "SearchText",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "DesignationsLog");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "DesignationsLog");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "Designations");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Designations");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "DepartmentsLog");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "DepartmentsLog");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Departments");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "CostCentersLog");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "CostCenters");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "CostCenters");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "CompetenciesLog");

            migrationBuilder.DropColumn(
                name: "DescriptionAr",
                table: "Competencies");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Competencies");

            migrationBuilder.DropColumn(
                name: "DefaultLanguage",
                table: "CompaniesLog");

            migrationBuilder.DropColumn(
                name: "LegalNameAr",
                table: "CompaniesLog");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "CompaniesLog");

            migrationBuilder.DropColumn(
                name: "DefaultLanguage",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "LegalNameAr",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "ClearanceStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "ClearanceDepartments");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "BranchesLog");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "Branches");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "BloodGroups");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "BiometricTypes");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "BiometricRegistrationStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "AttendanceZonesLog");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "AttendanceZones");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "AttendanceDevicesLog");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "AttendanceDevices");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "AppraisalCycleStatuses");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "ApplicationStages");


        }
    }
}
