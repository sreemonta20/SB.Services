using System;
using Microsoft.EntityFrameworkCore.Migrations;
using SBERP.Security.Persistence;

#nullable disable

namespace SBERP.Security.Migrations
{
    /// <inheritdoc />
    public partial class AddArabicLocalization : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RoleNameAr",
                table: "AppUserRolesLog",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RoleNameAr",
                table: "AppUserRoles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FullNameAr",
                table: "AppUserProfilesLog",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleAr",
                table: "AppUserProfilesLog",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreferredLanguage",
                table: "AppUserProfilesLog",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "en");

            migrationBuilder.AddColumn<string>(
                name: "FullNameAr",
                table: "AppUserProfiles",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitleAr",
                table: "AppUserProfiles",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreferredLanguage",
                table: "AppUserProfiles",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "en");

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "AppUserMenusLog",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NameAr",
                table: "AppUserMenus",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("05fbca7e-8d98-4c4b-9529-4dfb29db65fd"),
                column: "NameAr",
                value: "إعدادات الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("082295e5-cd29-4693-8cf9-8082d4f8e791"),
                column: "NameAr",
                value: "الشركة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("0e5e1b9e-840d-4f96-abd1-fdb3efb8a55d"),
                column: "NameAr",
                value: "قوائم دور المستخدم");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("171253a9-0beb-4722-8fc4-a4c18895b980"),
                column: "NameAr",
                value: "الموظف");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("2ac99ae0-c481-4a9c-a129-4cb3024b642e"),
                column: "NameAr",
                value: "الموارد البشرية");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("52d7e13b-ef24-4f17-937b-d6e8005a6658"),
                column: "NameAr",
                value: "الإعدادات");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("52f916cc-6c4d-4b4f-b884-4e89f1489b8d"),
                column: "NameAr",
                value: "إعدادات التطبيق");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000001"),
                column: "NameAr",
                value: "إعداد المؤسسة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000002"),
                column: "NameAr",
                value: "الوظيفة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000003"),
                column: "NameAr",
                value: "مركز التكلفة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000004"),
                column: "NameAr",
                value: "الدرجة الوظيفية");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000005"),
                column: "NameAr",
                value: "تقويم العطلات");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000006"),
                column: "NameAr",
                value: "التوظيف");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000007"),
                column: "NameAr",
                value: "طلب التوظيف");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000008"),
                column: "NameAr",
                value: "إعلان وظيفة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000009"),
                column: "NameAr",
                value: "مسار المتقدمين");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000010"),
                column: "NameAr",
                value: "التهيئة الوظيفية");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000011"),
                column: "NameAr",
                value: "التهيئة الوظيفية");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000012"),
                column: "NameAr",
                value: "الوقت والحضور");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000013"),
                column: "NameAr",
                value: "الوردية");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000014"),
                column: "NameAr",
                value: "العمل الإضافي");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000015"),
                column: "NameAr",
                value: "ملخص الحضور");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000016"),
                column: "NameAr",
                value: "الإجازات");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000017"),
                column: "NameAr",
                value: "طلب إجازة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000018"),
                column: "NameAr",
                value: "نوع الإجازة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000019"),
                column: "NameAr",
                value: "سياسة الإجازات");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000020"),
                column: "NameAr",
                value: "الرواتب");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000021"),
                column: "NameAr",
                value: "مسير الرواتب");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000022"),
                column: "NameAr",
                value: "هيكل الراتب");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000023"),
                column: "NameAr",
                value: "بند الراتب");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000024"),
                column: "NameAr",
                value: "قرض / سلفة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000025"),
                column: "NameAr",
                value: "الأداء");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000026"),
                column: "NameAr",
                value: "دورة التقييم");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000027"),
                column: "NameAr",
                value: "الهدف");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000028"),
                column: "NameAr",
                value: "تقييم الأداء");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000029"),
                column: "NameAr",
                value: "الجدارة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000030"),
                column: "NameAr",
                value: "إنهاء الخدمة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000031"),
                column: "NameAr",
                value: "إنهاء الخدمة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000100"),
                column: "NameAr",
                value: "الموارد البشرية الأساسية");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000200"),
                column: "NameAr",
                value: "تسجيل البصمة");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000201"),
                column: "NameAr",
                value: "سجل البصمات");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000202"),
                column: "NameAr",
                value: "جهاز الحضور");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("5e1d0000-0000-4000-8000-000000000203"),
                column: "NameAr",
                value: "نطاق المكتب");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("60aadc18-6b91-4cee-ace7-97700b685c98"),
                column: "NameAr",
                value: "دور المستخدم");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("88664718-2161-44ce-b940-39c952e7f56c"),
                column: "NameAr",
                value: "الفرع");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("89614ef6-4931-458f-8611-de1ea89a2c2d"),
                column: "NameAr",
                value: "المسمى الوظيفي");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("904b0d8a-cc96-4930-bb1c-65838af2b2ef"),
                column: "NameAr",
                value: "قائمة المستخدم");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("96695ca5-6010-474c-bfd1-f9746fabd81a"),
                column: "NameAr",
                value: "ملف المستخدم");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("a0116982-f0b2-4c4e-ab05-0a59b0b2a0b8"),
                column: "NameAr",
                value: "القسم");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("c15215c8-32ca-4182-9510-b57419708a80"),
                column: "NameAr",
                value: "الأمان");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("db0085b7-695d-4751-a190-6c52e3bb44f1"),
                column: "NameAr",
                value: "الرئيسية");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("e8038aef-f00b-4d01-a5d3-99da9cc1a56b"),
                column: "NameAr",
                value: "لوحة التحكم");

            migrationBuilder.UpdateData(
                table: "AppUserMenus",
                keyColumn: "Id",
                keyValue: new Guid("f0f0183b-7f60-4eb4-97d8-d2c15a4ae62c"),
                column: "NameAr",
                value: "الأعمال");


            // ---- Category B: seeded roles can be renamed by the customer ----
            // EF's generated UpdateData for AppUserRoles / AppUserProfiles was removed on purpose: the new
            // columns start NULL (PreferredLanguage gets its 'en' default), and the role names are filled
            // here only while still empty, so a customer's own text is never overwritten.
            migrationBuilder.Sql(
                "UPDATE dbo.AppUserRoles SET RoleNameAr = N'المسؤول' " +
                "WHERE Id = '1B15CE5A-56B3-4EB9-8286-6E27F770B0DA' AND RoleNameAr IS NULL;");
            migrationBuilder.Sql(
                "UPDATE dbo.AppUserRoles SET RoleNameAr = N'المستخدم' " +
                "WHERE Id = '10A9E9E7-CB24-4816-9B94-9DB275A40EDD' AND RoleNameAr IS NULL;");

            // SQL objects (functions, stored procedures, triggers) from Persistence/Sql/SecurityDB.sql, applied
            // after the new columns exist (the audit triggers copy them; the search parameters are now
            // NVARCHAR). Keep this call ONLY in the newest migration: when a migration is added, move the
            // call there (see SqlScriptHelper).
            SqlScriptHelper.ApplyAll(migrationBuilder);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RoleNameAr",
                table: "AppUserRolesLog");

            migrationBuilder.DropColumn(
                name: "RoleNameAr",
                table: "AppUserRoles");

            migrationBuilder.DropColumn(
                name: "FullNameAr",
                table: "AppUserProfilesLog");

            migrationBuilder.DropColumn(
                name: "JobTitleAr",
                table: "AppUserProfilesLog");

            migrationBuilder.DropColumn(
                name: "PreferredLanguage",
                table: "AppUserProfilesLog");

            migrationBuilder.DropColumn(
                name: "FullNameAr",
                table: "AppUserProfiles");

            migrationBuilder.DropColumn(
                name: "JobTitleAr",
                table: "AppUserProfiles");

            migrationBuilder.DropColumn(
                name: "PreferredLanguage",
                table: "AppUserProfiles");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "AppUserMenusLog");

            migrationBuilder.DropColumn(
                name: "NameAr",
                table: "AppUserMenus");
        }
    }
}
