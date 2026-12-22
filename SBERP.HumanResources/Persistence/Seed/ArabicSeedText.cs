using SBERP.HumanResources.Models.Base;

namespace SBERP.HumanResources.Persistence.Seed
{
    /// <summary>
    /// Arabic labels for the system lookups (category A in the Arabic localization plan:
    /// owned by the product, not editable by customers). <see cref="HumanResourcesDBContext"/>
    /// fills <see cref="BaseLookup.NameAr"/> from here for every seeded lookup row, and
    /// throws if a row has no Arabic label, so a new lookup value cannot ship without one.
    ///
    /// Modern Standard Arabic, Western digits (owner decision D3). Draft wording: a native
    /// HR reviewer checks it before release (decision D7). Keep the wording in step with the
    /// glossary in SBERP_Arabic_RTL_Localization_Plan.html §11.
    ///
    /// Customer-editable seed rows (departments, designations, shifts, leave types …) are
    /// category B: their Arabic is written by guarded SQL in the AddArabicLocalization
    /// migration, not here, so a later seed change never overwrites a customer's text.
    /// </summary>
    public static class ArabicSeedText
    {
        private static readonly Dictionary<string, Dictionary<string, string>> Lookups = new()
        {
            [nameof(GenderLookup)] = new() { ["MALE"] = "ذكر", ["FEMALE"] = "أنثى", ["OTHER"] = "آخر" },
            [nameof(MaritalStatusLookup)] = new()
            {
                ["SINGLE"] = "أعزب", ["MARRIED"] = "متزوج", ["DIVORCED"] = "مطلق", ["WIDOWED"] = "أرمل", ["SEPARATED"] = "منفصل"
            },
            // Blood groups are written with Latin letters in Arabic documents too.
            [nameof(BloodGroupLookup)] = new()
            {
                ["A_POS"] = "A+", ["A_NEG"] = "A-", ["B_POS"] = "B+", ["B_NEG"] = "B-",
                ["AB_POS"] = "AB+", ["AB_NEG"] = "AB-", ["O_POS"] = "O+", ["O_NEG"] = "O-"
            },
            [nameof(EmploymentTypeLookup)] = new()
            {
                ["FULL_TIME"] = "دوام كامل", ["PART_TIME"] = "دوام جزئي", ["CONTRACT"] = "عقد",
                ["INTERN"] = "متدرب", ["CONSULTANT"] = "مستشار", ["PROBATION"] = "فترة تجربة"
            },
            [nameof(EmploymentStatusLookup)] = new()
            {
                ["ACTIVE"] = "نشط", ["ON_LEAVE"] = "في إجازة", ["SUSPENDED"] = "موقوف عن العمل",
                ["RESIGNED"] = "مستقيل", ["TERMINATED"] = "منتهية خدمته", ["RETIRED"] = "متقاعد"
            },

            // ---- Module 0: Organization Setup ----
            [nameof(PositionStatusLookup)] = new()
            {
                ["DRAFT"] = "مسودة", ["OPEN"] = "شاغرة", ["FILLED"] = "مشغولة", ["ON_HOLD"] = "معلقة", ["CLOSED"] = "مغلقة"
            },
            [nameof(HolidayTypeLookup)] = new()
            {
                ["PUBLIC"] = "عطلة رسمية", ["RELIGIOUS"] = "دينية", ["NATIONAL"] = "وطنية",
                ["COMPANY"] = "عطلة الشركة", ["OPTIONAL"] = "اختيارية / مقيدة"
            },

            // ---- Module 1: Recruitment ----
            [nameof(RequisitionStatusLookup)] = new()
            {
                ["DRAFT"] = "مسودة", ["PENDING"] = "بانتظار الاعتماد", ["APPROVED"] = "معتمد", ["REJECTED"] = "مرفوض",
                ["ONHOLD"] = "معلق", ["CLOSED"] = "مغلق", ["FILLED"] = "تم شغل الوظيفة"
            },
            [nameof(JobPostingStatusLookup)] = new()
            {
                ["DRAFT"] = "مسودة", ["PUBLISHED"] = "منشور", ["PAUSED"] = "متوقف مؤقتًا", ["CLOSED"] = "مغلق", ["CANCELLED"] = "ملغى"
            },
            [nameof(ApplicationStageLookup)] = new()
            {
                ["APPLIED"] = "تم التقديم", ["SCREENING"] = "الفرز", ["SHORTLISTED"] = "القائمة المختصرة", ["INTERVIEW"] = "المقابلة",
                ["OFFER"] = "العرض الوظيفي", ["HIRED"] = "تم التعيين", ["REJECTED"] = "مرفوض", ["WITHDRAWN"] = "منسحب"
            },
            [nameof(InterviewModeLookup)] = new()
            {
                ["INPERSON"] = "حضوري", ["VIDEO"] = "مكالمة فيديو", ["PHONE"] = "هاتفي", ["TEST"] = "اختبار تقييم"
            },
            [nameof(OfferStatusLookup)] = new()
            {
                ["DRAFT"] = "مسودة", ["ISSUED"] = "صادر", ["ACCEPTED"] = "مقبول", ["DECLINED"] = "مرفوض",
                ["EXPIRED"] = "منتهي الصلاحية", ["WITHDRAWN"] = "مسحوب"
            },

            // ---- Module 2: Onboarding ----
            [nameof(OnboardingStatusLookup)] = new()
            {
                ["INITIATED"] = "بدأت", ["INPROGRESS"] = "قيد التنفيذ", ["COMPLETED"] = "مكتمل", ["CANCELLED"] = "ملغى"
            },
            [nameof(OnboardingTaskStatusLookup)] = new()
            {
                ["PENDING"] = "قيد الانتظار", ["INPROGRESS"] = "قيد التنفيذ", ["DONE"] = "منجز", ["NA"] = "غير منطبق"
            },

            // ---- Module 4: Time & Attendance ----
            [nameof(OvertimeStatusLookup)] = new()
            {
                ["PENDING"] = "قيد الانتظار", ["APPROVED"] = "معتمد", ["REJECTED"] = "مرفوض", ["CANCELLED"] = "ملغى"
            },
            [nameof(RegularizationStatusLookup)] = new()
            {
                ["PENDING"] = "قيد الانتظار", ["APPROVED"] = "معتمد", ["REJECTED"] = "مرفوض", ["CANCELLED"] = "ملغى"
            },
            [nameof(RegularizationTypeLookup)] = new()
            {
                ["MISSED_IN"] = "عدم تسجيل الحضور", ["MISSED_OUT"] = "عدم تسجيل الانصراف", ["WRONG_TIME"] = "وقت بصمة خاطئ",
                ["FORGOT"] = "نسيان التسجيل", ["ON_DUTY"] = "مهمة عمل / عمل ميداني"
            },
            [nameof(BiometricTypeLookup)] = new() { ["FINGERPRINT"] = "بصمة الإصبع", ["FACE"] = "بصمة الوجه" },
            [nameof(BiometricRegistrationStatusLookup)] = new()
            {
                ["PENDING"] = "بانتظار التحقق", ["ACTIVE"] = "نشط", ["REVOKED"] = "ملغى"
            },
            [nameof(PunchSourceLookup)] = new() { ["MOBILE"] = "تطبيق الجوال", ["TERMINAL"] = "جهاز الباب", ["MANUAL"] = "يدوي" },
            [nameof(PunchStatusLookup)] = new() { ["ACCEPTED"] = "مقبول", ["DUPLICATE"] = "مكرر", ["REJECTED"] = "مرفوض" },

            // ---- Module 5: Leave ----
            [nameof(LeaveApplicationStatusLookup)] = new()
            {
                ["PENDING"] = "قيد الانتظار", ["APPROVED"] = "معتمد", ["REJECTED"] = "مرفوض", ["CANCELLED"] = "ملغى", ["WITHDRAWN"] = "مسحوب"
            },
            [nameof(LeaveTransactionTypeLookup)] = new()
            {
                ["GRANT"] = "رصيد سنوي ممنوح", ["ACCRUAL"] = "استحقاق شهري", ["CARRY_FORWARD"] = "ترحيل الرصيد",
                ["DEDUCTION"] = "خصم (إجازة معتمدة)", ["REVERSAL"] = "عكس (إجازة ملغاة)", ["ADJUSTMENT"] = "تعديل يدوي",
                ["ENCASHMENT"] = "صرف بدل نقدي"
            },

            // ---- Module 6: Payroll ----
            [nameof(PayComponentTypeLookup)] = new() { ["EARNING"] = "استحقاق", ["DEDUCTION"] = "استقطاع" },
            [nameof(PayrollRunStatusLookup)] = new()
            {
                ["DRAFT"] = "مسودة", ["PROCESSED"] = "تمت المعالجة", ["APPROVED"] = "معتمد", ["PAID"] = "مدفوع", ["CANCELLED"] = "ملغى"
            },
            [nameof(LoanStatusLookup)] = new() { ["ACTIVE"] = "نشط", ["CLOSED"] = "مغلق", ["CANCELLED"] = "ملغى" },

            // ---- Module 7: Performance ----
            [nameof(AppraisalCycleStatusLookup)] = new() { ["DRAFT"] = "مسودة", ["ACTIVE"] = "نشط", ["CLOSED"] = "مغلق" },
            [nameof(GoalStatusLookup)] = new()
            {
                ["DRAFT"] = "مسودة", ["ACTIVE"] = "نشط", ["COMPLETED"] = "مكتمل", ["CANCELLED"] = "ملغى"
            },
            [nameof(ReviewStatusLookup)] = new()
            {
                ["NOT_STARTED"] = "لم يبدأ", ["SELF_ASSESSMENT"] = "التقييم الذاتي", ["MANAGER_REVIEW"] = "تقييم المدير",
                ["COMPLETED"] = "مكتمل", ["ACKNOWLEDGED"] = "تم الاطلاع"
            },
            [nameof(RatingItemTypeLookup)] = new() { ["GOAL"] = "هدف", ["COMPETENCY"] = "جدارة" },

            // ---- Module 8: Separation ----
            [nameof(SeparationTypeLookup)] = new()
            {
                ["RESIGNATION"] = "استقالة", ["TERMINATION"] = "إنهاء خدمة", ["RETIREMENT"] = "تقاعد",
                ["END_OF_CONTRACT"] = "انتهاء العقد", ["DEATH"] = "وفاة"
            },
            [nameof(SeparationStatusLookup)] = new()
            {
                ["DRAFT"] = "مسودة", ["PENDING"] = "بانتظار الاعتماد", ["APPROVED"] = "معتمد", ["IN_CLEARANCE"] = "قيد إخلاء الطرف",
                ["SETTLED"] = "تمت التسوية", ["COMPLETED"] = "مكتمل", ["CANCELLED"] = "ملغى"
            },
            [nameof(ClearanceStatusLookup)] = new() { ["PENDING"] = "قيد الانتظار", ["CLEARED"] = "تم إخلاء الطرف", ["BLOCKED"] = "موقوف" },
            [nameof(ClearanceDepartmentLookup)] = new()
            {
                ["IT"] = "تقنية المعلومات / الأنظمة", ["FINANCE"] = "المالية / الحسابات", ["HR"] = "الموارد البشرية",
                ["ADMIN"] = "الإدارة / المرافق", ["MANAGER"] = "المدير المباشر"
            },
        };

        /// <summary>Arabic label of a seeded lookup value; throws when it is missing.</summary>
        public static string Lookup<T>(string code) where T : BaseLookup
            => Lookups.TryGetValue(typeof(T).Name, out var byCode) && byCode.TryGetValue(code, out var ar)
                ? ar
                : throw new InvalidOperationException(
                    $"No Arabic label for {typeof(T).Name}.{code}. Add it to {nameof(ArabicSeedText)}.");
    }
}
