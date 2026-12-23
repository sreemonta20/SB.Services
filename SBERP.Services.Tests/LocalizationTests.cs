using System.Globalization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using SBERP.Shared.Localization;
using Xunit;

namespace SBERP.Services.Tests;

/// <summary>Arabic localization: shared helpers and culture safety (plan §7.3).</summary>
public class LocalizationTests
{
    [Theory]
    [InlineData("أحمد", "احمد")]
    [InlineData("إبراهيم", "ابراهيم")]
    [InlineData("مُحَمَّد", "محمد")]              // vowel marks dropped
    [InlineData("فاطمة", "فاطمه")]               // teh marbuta
    [InlineData("مصطفى", "مصطفي")]              // alef maqsura
    [InlineData("عـــلي", "علي")]                 // tatweel
    [InlineData("EMP-٠١٢", "emp-012")]            // Arabic-Indic digits, lower case
    [InlineData("  John   SMITH ", "john smith")]
    [InlineData(null, "")]
    [InlineData("علی", "علي")]                    // Persian yeh
    [InlineData("کریم", "كريم")]                  // Persian keheh and yeh
    [InlineData("\u200Fمحمد\u200E", "محمد")]     // direction marks from copied text
    [InlineData("\u064E ali \u064E", "ali")]      // a dropped mark next to a space leaves no edge space
    public void Normalize_folds_spelling_variants(string? input, string expected)
        => Assert.Equal(expected, ArabicText.Normalize(input));

    [Fact]
    public void BuildSearchText_joins_and_truncates()
    {
        Assert.Equal("john smith جون سميث emp-001", ArabicText.BuildSearchText(400, "John Smith", "جون سميث", null, "EMP-001"));
        Assert.Equal(5, ArabicText.BuildSearchText(5, "abcdefgh").Length);
        // the limit never splits a surrogate pair (a lone surrogate is not valid text)
        Assert.Equal("ab", ArabicText.BuildSearchText(3, "ab\U0001F600"));
    }

    [Theory]
    [InlineData("ar", "ar")]
    [InlineData("AR-ae", "ar")]
    [InlineData("en-US", "en")]
    [InlineData("fr", "en")]
    [InlineData(null, "en")]
    public void Language_is_normalised(string? input, string expected)
        => Assert.Equal(expected, SberpLanguage.Normalize(input));

    [Fact]
    public void Pick_falls_back_to_English()
    {
        Assert.Equal("قسم", SberpLanguage.Pick("Dept", "قسم", "ar"));
        Assert.Equal("Dept", SberpLanguage.Pick("Dept", "  ", "ar"));
        Assert.Equal("Dept", SberpLanguage.Pick("Dept", "قسم", "en"));
    }

    [Fact]
    public void SharedText_has_both_languages()
    {
        Assert.StartsWith("An unexpected", SharedText.Get(SharedText.UnexpectedError, "en"));
        Assert.StartsWith("حدث خطأ", SharedText.Get(SharedText.UnexpectedError, "ar"));
        Assert.Equal("UNKNOWN_CODE", SharedText.Get("UNKNOWN_CODE", "ar"));
    }

    [Theory]
    [InlineData("ar-SA,ar;q=0.9", null, null, "ar")]
    [InlineData("en-US", null, null, "en")]
    [InlineData("fr-FR", null, null, "en")]
    [InlineData("en", "ar", null, "ar")]          // cookie beats the header
    [InlineData("ar", "en", "ar", "ar")]          // query string beats both
    public async Task Request_sets_only_the_UI_culture(string acceptLanguage, string? cookie, string? query, string expectedUi)
    {
        var server = CultureInfo.GetCultureInfo("en-US");
        var options = LocalizationExtensions.CreateOptions(server);
        var context = new DefaultHttpContext();
        context.Request.Headers.AcceptLanguage = acceptLanguage;
        if (cookie != null) context.Request.Headers.Cookie = $"{SberpLanguage.CookieName}={cookie}";
        if (query != null) context.Request.QueryString = new QueryString($"?ui-culture={query}");

        CultureInfo? seenCulture = null, seenUi = null; string? seenLang = null;
        var middleware = new RequestLocalizationMiddleware(_ =>
        {
            seenCulture = CultureInfo.CurrentCulture; seenUi = CultureInfo.CurrentUICulture; seenLang = SberpLanguage.Current;
            return Task.CompletedTask;
        }, Microsoft.Extensions.Options.Options.Create(options), Microsoft.Extensions.Logging.Abstractions.NullLoggerFactory.Instance);
        await middleware.Invoke(context);

        Assert.Equal(expectedUi, seenUi!.TwoLetterISOLanguageName);
        Assert.Equal(expectedUi, seenLang);
        Assert.Equal(server, seenCulture);                                    // formatting culture never changes
        Assert.Equal(expectedUi, SberpLanguage.For(context));                 // readable after the middleware too
    }

    [Fact]
    public void Arabic_ui_culture_does_not_change_invariant_formatting()
    {
        var before = (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture);
        try
        {
            CultureInfo.CurrentUICulture = new CultureInfo("ar-SA");
            var date = new DateTime(2026, 12, 22, 14, 5, 0);
            Assert.Equal("2026-12-22T14:05:00", date.ToString("s", CultureInfo.InvariantCulture));
            Assert.Equal("1234.5", 1234.5m.ToString(CultureInfo.InvariantCulture));
            Assert.Equal(1234.5m, decimal.Parse("1234.5", CultureInfo.InvariantCulture));
            // The trap the rule avoids: ar-SA as the *formatting* culture uses the Hijri calendar.
            Assert.IsType<UmAlQuraCalendar>(new CultureInfo("ar-SA").DateTimeFormat.Calendar);
        }
        finally { (CultureInfo.CurrentCulture, CultureInfo.CurrentUICulture) = before; }
    }
}
