using SBERP.Security.Models.Base;

namespace SBERP.Security.Persistence.Seed
{
    /// <summary>
    /// Arabic labels for the seeded navigation menu (category A in the Arabic localization
    /// plan). SecurityDBContext passes every seeded <see cref="AppUserMenu"/> through
    /// <see cref="WithArabic"/>, which fills <see cref="AppUserMenu.NameAr"/> by the English
    /// name and throws when one is missing, so a new menu row cannot ship without Arabic.
    ///
    /// Modern Standard Arabic, draft wording for native review (decision D7); keep it in
    /// step with the glossary in SBERP_Arabic_RTL_Localization_Plan.html §11.
    /// </summary>
    public static class ArabicMenuText
    {
        private static readonly Dictionary<string, string> Menus = new()
        {
            // Headers and modules
            ["Home"] = "الرئيسية",
            ["Dashboard"] = "لوحة التحكم",
            ["Business"] = "الأعمال",
            ["Settings"] = "الإعدادات",
            ["App Settings"] = "إعدادات التطبيق",
            ["Security"] = "الأمان",
            ["Human Resources"] = "الموارد البشرية",

            // Security
            ["User Role"] = "دور المستخدم",
            ["User Menu"] = "قائمة المستخدم",
            ["User Role Menu"] = "قوائم دور المستخدم",
            ["User Profile"] = "ملف المستخدم",

            // HR sub-modules
            ["Core HR"] = "الموارد البشرية الأساسية",
            ["Organization Setup"] = "إعداد المؤسسة",
            ["Recruitment"] = "التوظيف",
            ["Onboarding"] = "التهيئة الوظيفية",
            ["Time & Attendance"] = "الوقت والحضور",
            ["Leave"] = "الإجازات",
            ["Payroll"] = "الرواتب",
            ["Performance"] = "الأداء",
            ["Separation"] = "إنهاء الخدمة",

            // Core HR
            ["Company"] = "الشركة",
            ["Branch"] = "الفرع",
            ["Department"] = "القسم",
            ["Designation"] = "المسمى الوظيفي",
            ["Employee"] = "الموظف",
            ["HR Settings"] = "إعدادات الموارد البشرية",

            // Organization Setup
            ["Position"] = "الوظيفة",
            ["Cost Center"] = "مركز التكلفة",
            ["Job Grade"] = "الدرجة الوظيفية",
            ["Holiday Calendar"] = "تقويم العطلات",

            // Recruitment
            ["Requisition"] = "طلب التوظيف",
            ["Job Posting"] = "إعلان وظيفة",
            ["Applicant Pipeline"] = "مسار المتقدمين",

            // Time & Attendance
            ["Shift"] = "الوردية",
            ["Overtime"] = "العمل الإضافي",
            ["Attendance Summary"] = "ملخص الحضور",
            ["Biometric Registration"] = "تسجيل البصمة",
            ["Attendance Punch Log"] = "سجل البصمات",
            ["Attendance Device"] = "جهاز الحضور",
            ["Office Zone"] = "نطاق المكتب",

            // Leave
            ["Leave Application"] = "طلب إجازة",
            ["Leave Type"] = "نوع الإجازة",
            ["Leave Policy"] = "سياسة الإجازات",

            // Payroll
            ["Payroll Run"] = "مسير الرواتب",
            ["Salary Structure"] = "هيكل الراتب",
            ["Pay Component"] = "بند الراتب",
            ["Loan / Advance"] = "قرض / سلفة",

            // Performance
            ["Appraisal Cycle"] = "دورة التقييم",
            ["Goal"] = "الهدف",
            ["Review"] = "تقييم الأداء",
            ["Competency"] = "الجدارة",
        };

        /// <summary>Sets NameAr on each menu from its English Name; throws when a label is missing.</summary>
        public static AppUserMenu[] WithArabic(IEnumerable<AppUserMenu> menus)
        {
            var list = menus.ToArray();
            foreach (var m in list)
            {
                m.NameAr = Menus.TryGetValue(m.Name ?? "", out var ar)
                    ? ar
                    : throw new InvalidOperationException(
                        $"No Arabic label for menu '{m.Name}' ({m.Id}). Add it to {nameof(ArabicMenuText)}.");
            }
            return list;
        }
    }
}
