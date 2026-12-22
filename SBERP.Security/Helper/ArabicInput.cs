namespace SBERP.Security.Helper
{
    /// <summary>
    /// Rules for the optional Arabic fields (NameAr, RoleNameAr, FullNameAr, JobTitleAr): never required,
    /// limited to the column size, no control or bidi-override characters.
    /// Request convention: <c>null</c> = keep the stored value (older clients do not send the field),
    /// empty / blank = clear it, anything else = trimmed and stored.
    /// </summary>
    public static class ArabicInput
    {
        /// <summary>The MessageCode and its argument when the value is not acceptable, otherwise null.</summary>
        public static (string Code, object[] Args)? Validate(string? value, int maxLength)
        {
            if (string.IsNullOrWhiteSpace(value)) return null;
            string trimmed = value.Trim();
            if (trimmed.Length > maxLength)
                return (nameof(ConstantSupplier.ARABIC_TEXT_TOO_LONG_MSG), new object[] { maxLength });
            foreach (char c in trimmed)
            {
                // control characters and the bidi embedding / override / isolate marks (text spoofing)
                if (char.IsControl(c) || c is >= '\u202A' and <= '\u202E' || c is >= '\u2066' and <= '\u2069')
                    return (nameof(ConstantSupplier.ARABIC_TEXT_INVALID_MSG), Array.Empty<object>());
            }
            return null;
        }

        /// <summary>First failing field of several (value, max length) pairs, or null when all are fine.</summary>
        public static (string Code, object[] Args)? ValidateAll(params (string? Value, int MaxLength)[] fields)
        {
            foreach (var (value, max) in fields)
                if (Validate(value, max) is { } error) return error;
            return null;
        }

        /// <summary>The value to store: <paramref name="current"/> when the request value is null, null when blank, else trimmed.</summary>
        public static string? Apply(string? requestValue, string? current)
            => requestValue == null ? current : (string.IsNullOrWhiteSpace(requestValue) ? null : requestValue.Trim());

        /// <summary>Value for a new row: null when blank, else trimmed.</summary>
        public static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}
