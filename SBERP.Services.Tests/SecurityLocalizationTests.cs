using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SBERP.EmailService.Service;
using SBERP.Security.Helper;
using SBERP.Security.Models.Response;
using SBERP.Security.Service;
using Xunit;

namespace SBERP.Services.Tests;

/// <summary>Security service Arabic localization: message texts, language endpoint rules, e-mail template choice.</summary>
public class SecurityLocalizationTests
{
    private static readonly string SecurityDir = FindSecurityProjectDir();

    private static string FindSecurityProjectDir()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, "SBERP.Security", "Resources")))
            dir = dir.Parent;
        Assert.NotNull(dir);
        return Path.Combine(dir!.FullName, "SBERP.Security");
    }

    private static Dictionary<string, string> ReadResx(string fileName)
        => XDocument.Load(Path.Combine(SecurityDir, "Resources", fileName))
            .Root!.Elements("data")
            .ToDictionary(d => (string)d.Attribute("name")!, d => (string?)d.Element("value") ?? string.Empty);

    private static IEnumerable<int> Placeholders(string text)
        => Regex.Matches(text, @"\{(\d+)(:[^}]*)?\}").Select(m => int.Parse(m.Groups[1].Value)).Distinct().OrderBy(i => i);

    private static bool HasArabicLetter(string text) => text.Any(c => c is >= '\u0600' and <= '\u06FF');

    [Fact]
    public void Resx_files_have_the_same_keys_and_placeholders()
    {
        var en = ReadResx("Messages.resx");
        var ar = ReadResx("Messages.ar.resx");

        Assert.True(en.Count >= 100, $"only {en.Count} English entries");
        Assert.Empty(en.Keys.Except(ar.Keys));
        Assert.Empty(ar.Keys.Except(en.Keys));
        foreach (var (key, english) in en)
        {
            string arabic = ar[key];
            Assert.False(string.IsNullOrWhiteSpace(english), key);
            Assert.True(HasArabicLetter(arabic), $"{key} has no Arabic text");
            Assert.Equal(Placeholders(english), Placeholders(arabic));
            Assert.DoesNotContain(arabic, c => c is >= '\u0660' and <= '\u0669');   // Western digits only (D3)
        }
    }

    [Fact]
    public void Message_codes_are_ConstantSupplier_names_with_the_same_English_text()
    {
        var en = ReadResx("Messages.resx");
        var constants = typeof(ConstantSupplier).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.IsLiteral && f.FieldType == typeof(string))
            .ToDictionary(f => f.Name, f => (string)f.GetRawConstantValue()!);
        foreach (var (key, english) in en.Where(e => !e.Key.StartsWith("NOTIF_") && !e.Key.StartsWith("EMAIL_")))
        {
            Assert.True(constants.ContainsKey(key), $"{key} is not a ConstantSupplier constant");
            Assert.Equal(constants[key], english);
        }
        // every NotificationText key has a text
        foreach (var field in typeof(NotificationText).GetFields(BindingFlags.Public | BindingFlags.Static))
            Assert.True(en.ContainsKey((string)field.GetRawConstantValue()!), field.Name);
    }

    [Fact]
    public void Texts_are_read_in_both_languages_from_the_satellite_assembly()
    {
        Assert.Equal(ConstantSupplier.AUTH_INVALID_CREDENTIAL_MSG, SecurityText.Get(nameof(ConstantSupplier.AUTH_INVALID_CREDENTIAL_MSG), "en"));
        Assert.Equal("اسم المستخدم أو كلمة المرور غير صحيحة.", SecurityText.Get(nameof(ConstantSupplier.AUTH_INVALID_CREDENTIAL_MSG), "ar"));
        Assert.Equal("UNKNOWN_CODE_X", SecurityText.Get("UNKNOWN_CODE_X", "ar"));
        // placeholders are filled with Western digits even for Arabic
        Assert.Contains("15", SecurityText.Get(nameof(ConstantSupplier.AUTH_ACCOUNT_LOCKED_MSG), "ar", 15));
        Assert.Contains("31/12/2026", SecurityText.Get(NotificationText.AccessEndMessage, "ar", new DateTime(2026, 12, 31)));
        Assert.Contains("31 Dec 2026", SecurityText.Get(NotificationText.AccessEndMessage, "en", new DateTime(2026, 12, 31)));
    }

    [Fact]
    public void Localize_sets_the_code_from_the_English_text_and_translates()
    {
        var response = new DataResponse { Success = false, Message = ConstantSupplier.EXIST_ROLE };
        SecurityText.Localize(response, "ar");
        Assert.Equal(nameof(ConstantSupplier.EXIST_ROLE), response.MessageCode);
        Assert.True(HasArabicLetter(response.Message!));

        var english = new DataResponse { Message = ConstantSupplier.USER_MENU_SAVE_SUCCESS };
        SecurityText.Localize(english, "en");
        Assert.Equal(nameof(ConstantSupplier.USER_MENU_SAVE_SUCCESS), english.MessageCode);
        Assert.Equal(ConstantSupplier.USER_MENU_SAVE_SUCCESS, english.Message);

        // free text (not a known message) is left as it is, without a code
        var other = new DataResponse { Message = "something else" };
        SecurityText.Localize(other, "ar");
        Assert.Null(other.MessageCode);
        Assert.Equal("something else", other.Message);

        // a text with placeholders and its arguments: lockout minutes in the request language
        var locked = new DataResponse { Message = string.Format(ConstantSupplier.AUTH_ACCOUNT_LOCKED_MSG, 7),
                                        MessageCode = nameof(ConstantSupplier.AUTH_ACCOUNT_LOCKED_MSG), MessageArgs = new object?[] { 7 } };
        SecurityText.Localize(locked, "ar");
        Assert.True(HasArabicLetter(locked.Message!));
        Assert.Contains("7", locked.Message);

        // placeholders but no arguments: keep the service's already formatted text
        var noArgs = new DataResponse { Message = "Too many failed login attempts. Your account is locked for 3 minute(s); please try again later.",
                                        MessageCode = nameof(ConstantSupplier.AUTH_ACCOUNT_LOCKED_MSG) };
        SecurityText.Localize(noArgs, "ar");
        Assert.StartsWith("Too many", noArgs.Message);
    }

    [Theory]
    [InlineData("en", true)]
    [InlineData("ar", true)]
    [InlineData("AR", true)]
    [InlineData(" ar ", true)]
    [InlineData("fr", false)]
    [InlineData("arabic", false)]
    [InlineData("ar-AE", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Preferred_language_accepts_only_en_or_ar(string? language, bool valid)
    {
        string? error = UserService.ValidatePreferredLanguage(language);
        if (valid) Assert.Null(error);
        else Assert.Equal(nameof(ConstantSupplier.PREFERRED_LANGUAGE_INVALID_MSG), error);
    }

    [Fact]
    public void Arabic_input_is_optional_limited_and_clean()
    {
        Assert.Null(ArabicInput.Validate(null, 50));
        Assert.Null(ArabicInput.Validate("   ", 50));
        Assert.Null(ArabicInput.Validate("المسؤول", 50));
        Assert.Equal(nameof(ConstantSupplier.ARABIC_TEXT_TOO_LONG_MSG), ArabicInput.Validate(new string('ا', 51), 50)!.Value.Code);
        Assert.Equal(nameof(ConstantSupplier.ARABIC_TEXT_INVALID_MSG), ArabicInput.Validate("اسم\u0007", 50)!.Value.Code);
        Assert.Equal(nameof(ConstantSupplier.ARABIC_TEXT_INVALID_MSG), ArabicInput.Validate("\u202Eاسم", 50)!.Value.Code);

        Assert.Equal("قديم", ArabicInput.Apply(null, "قديم"));      // not sent: keep
        Assert.Null(ArabicInput.Apply("  ", "قديم"));                 // blank: clear
        Assert.Equal("جديد", ArabicInput.Apply(" جديد ", "قديم"));   // trimmed
    }

    [Theory]
    [InlineData("EmailTemplates/emailblocknotice.html", "ar", "EmailTemplates/emailblocknotice.ar.html")]
    [InlineData("EmailTemplates/emailblocknotice.html", "AR-ae", "EmailTemplates/emailblocknotice.ar.html")]
    [InlineData("EmailTemplates/emailblocknotice.html", "en", "EmailTemplates/emailblocknotice.html")]
    [InlineData("EmailTemplates/emailblocknotice.html", null, "EmailTemplates/emailblocknotice.html")]
    [InlineData("EmailTemplates/emailblocknotice.ar.html", "ar", "EmailTemplates/emailblocknotice.ar.html")]
    public void Email_template_follows_the_recipient_language(string path, string? language, string expected)
        => Assert.Equal(expected, EmailTemplate.ForLanguage(path, language));

    [Fact]
    public void Arabic_lockout_template_is_right_to_left_with_the_same_placeholders()
    {
        Assert.Equal("EmailTemplates/emailblocknotice.html", EmailTemplate.Default("EmailTemplates/emailblocknotice.ar.html"));
        string arabic = File.ReadAllText(Path.Combine(SecurityDir, "EmailTemplates", "emailblocknotice.ar.html"));
        Assert.Contains("lang=\"ar\"", arabic);
        Assert.Contains("dir=\"rtl\"", arabic);
        Assert.Contains("Tahoma", arabic);
        foreach (var placeholder in new[] { "{Name}", "{Title}", "{Url}", "{Description}" })
            Assert.Contains(placeholder, arabic);
    }
}
