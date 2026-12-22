using System.ComponentModel.DataAnnotations;

namespace SBERP.HumanResources.Helper
{
    /// <summary>
    /// Validation for the optional Arabic twin fields (NameAr, TitleAr, DescriptionAr, …): never required,
    /// at most <see cref="MaxLength"/> characters after trimming, and no control characters (tab, CR and LF
    /// are allowed in multi-line descriptions). The error text is localized through HrMessages.
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public sealed class LocalizedTextAttribute : ValidationAttribute
    {
        public int MaxLength { get; }
        public bool MultiLine { get; init; }

        public LocalizedTextAttribute(int maxLength) => MaxLength = maxLength;

        public static bool IsValidText(string? text, int maxLength, bool multiLine = false)
        {
            if (string.IsNullOrWhiteSpace(text)) return true;
            var t = text.Trim();
            if (t.Length > maxLength) return false;
            foreach (var ch in t)
            {
                if (multiLine && (ch == '\r' || ch == '\n' || ch == '\t')) continue;
                if (char.IsControl(ch)) return false;
            }
            return true;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string s || IsValidText(s, MaxLength, MultiLine)) return ValidationResult.Success;
            var field = validationContext.DisplayName ?? validationContext.MemberName ?? "Value";
            return new ValidationResult(
                HrMessages.Format(nameof(ConstantSupplier.LOCALIZED_TEXT_INVALID), null, field, MaxLength),
                validationContext.MemberName == null ? null : new[] { validationContext.MemberName });
        }
    }
}
