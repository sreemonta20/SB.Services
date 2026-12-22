using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Text.RegularExpressions;
using SBERP.HumanResources.Helper;
using Xunit;

namespace SBERP.Services.Tests;

/// <summary>HumanResources messages: en/ar resource parity and message-code mapping (Arabic Phase 3).</summary>
public class HrLocalizationTests
{
    private static readonly ResourceManager Rm =
        new("SBERP.HumanResources.Resources.Messages", typeof(HrMessages).Assembly);

    private static Dictionary<string, string> Entries(CultureInfo culture)
    {
        var set = Rm.GetResourceSet(culture, createIfNotExists: true, tryParents: false)
                  ?? throw new InvalidOperationException($"No resources for '{culture.Name}'.");
        return set.Cast<DictionaryEntry>().ToDictionary(e => (string)e.Key, e => (string)e.Value!);
    }

    private static readonly Regex Placeholder = new(@"\{\d+\}", RegexOptions.Compiled);

    [Fact]
    public void English_and_Arabic_resources_have_the_same_keys()
    {
        var en = Entries(CultureInfo.InvariantCulture);
        var ar = Entries(new CultureInfo("ar"));
        Assert.NotEmpty(en);
        Assert.Empty(en.Keys.Except(ar.Keys));
        Assert.Empty(ar.Keys.Except(en.Keys));
        Assert.All(ar, kv => Assert.False(string.IsNullOrWhiteSpace(kv.Value), kv.Key));
    }

    [Fact]
    public void Arabic_texts_keep_the_same_placeholders()
    {
        var en = Entries(CultureInfo.InvariantCulture);
        var ar = Entries(new CultureInfo("ar"));
        foreach (var (key, text) in en)
        {
            var want = Placeholder.Matches(text).Select(m => m.Value).Distinct().OrderBy(x => x);
            var got = Placeholder.Matches(ar[key]).Select(m => m.Value).Distinct().OrderBy(x => x);
            Assert.True(want.SequenceEqual(got), $"{key}: '{text}' vs '{ar[key]}'");
        }
    }

    [Fact]
    public void Every_message_code_is_a_ConstantSupplier_constant_with_the_same_English_text()
    {
        var constants = typeof(ConstantSupplier)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .ToDictionary(f => f.Name, f => (string)f.GetRawConstantValue()!);
        foreach (var (code, text) in Entries(CultureInfo.InvariantCulture))
        {
            Assert.True(constants.ContainsKey(code), $"resx key without constant: {code}");
            Assert.Equal(constants[code], text);
        }
    }

    [Fact]
    public void Resolve_maps_English_text_and_codes_to_the_localized_text()
    {
        var (code, en) = HrMessages.Resolve(ConstantSupplier.COMPANY_NOT_FOUND, "en");
        Assert.Equal(nameof(ConstantSupplier.COMPANY_NOT_FOUND), code);
        Assert.Equal(ConstantSupplier.COMPANY_NOT_FOUND, en);

        var (code2, ar) = HrMessages.Resolve(nameof(ConstantSupplier.COMPANY_NOT_FOUND), "ar");
        Assert.Equal(code, code2);
        Assert.NotEqual(en, ar);
        Assert.Contains(ar!, c => c is >= '\u0600' and <= '\u06FF');

        // free text (an SP message without a code) passes through unchanged
        Assert.Equal((null, "Some free text"), HrMessages.Resolve("Some free text", "ar"));
    }

    [Fact]
    public void Packed_codes_fill_the_counts_with_the_invariant_culture()
    {
        var packed = HrMessages.Pack(nameof(ConstantSupplier.PAYROLL_PROCESSED), "12");
        var (code, text) = HrMessages.Resolve(packed, "en");
        Assert.Equal(nameof(ConstantSupplier.PAYROLL_PROCESSED), code);
        Assert.Equal("Payroll processed for 12 employee(s).", text);
        Assert.Contains("12", HrMessages.Resolve(packed, "ar").text);
    }

    [Fact]
    public void Utilities_fill_message_and_message_code_from_the_request_language()
    {
        var saved = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("ar");
            var r = Utilities.Warn(ConstantSupplier.COMPANY_NOT_FOUND);
            Assert.Equal(nameof(ConstantSupplier.COMPANY_NOT_FOUND), r.MessageCode);
            Assert.Equal(HrMessages.Text(nameof(ConstantSupplier.COMPANY_NOT_FOUND), "ar"), r.Message);

            CultureInfo.CurrentUICulture = new CultureInfo("en");
            var ok = Utilities.Ok(nameof(ConstantSupplier.COMPANY_FETCH_SUCCESS), null);
            Assert.Equal(nameof(ConstantSupplier.COMPANY_FETCH_SUCCESS), ok.MessageCode);
            Assert.Equal(ConstantSupplier.COMPANY_FETCH_SUCCESS, ok.Message);
        }
        finally { CultureInfo.CurrentUICulture = saved; }
    }

    [Theory]
    [InlineData(null, 10, false, true)]
    [InlineData("", 10, false, true)]
    [InlineData("الهندسة", 10, false, true)]
    [InlineData("الموارد البشرية", 10, false, false)]   // too long
    [InlineData("سطر\nسطر", 20, false, false)]          // control character in a name
    [InlineData("سطر\r\nسطر", 20, true, true)]          // line breaks allowed in descriptions
    [InlineData("a\u0007b", 20, true, false)]
    public void Arabic_fields_are_optional_and_bounded(string? text, int max, bool multiLine, bool valid)
        => Assert.Equal(valid, LocalizedTextAttribute.IsValidText(text, max, multiLine));

    [Theory]
    [InlineData(null, "قديم", "قديم")]     // not sent by an older client: keep
    [InlineData("  ", "قديم", null)]       // blank: clear
    [InlineData(" جديد ", "قديم", "جديد")]
    public void Twin_keeps_clears_or_trims(string? incoming, string? current, string? expected)
        => Assert.Equal(expected, Utilities.Twin(incoming, current));
}
