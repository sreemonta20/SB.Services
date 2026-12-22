using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;

namespace SBERP.Shared.Localization
{
    /// <summary>
    /// Request localization shared by every SBERP service.
    /// <para>
    /// Only the UI culture follows the request (it chooses the .resx strings). The formatting culture
    /// (<see cref="CultureInfo.CurrentCulture"/>) stays the server's own for every request: on Windows
    /// "ar-SA" formats dates with the Hijri (Umm al-Qura) calendar and some Arabic cultures use
    /// Arabic-Indic digits, which would corrupt SQL parameters, logs, file names and the signed
    /// biometric messages. Keep CultureInfo.InvariantCulture in Parse/ToString as before.
    /// </para>
    /// Program.cs:
    /// <code>
    /// builder.Services.AddSberpLocalization();
    /// ...
    /// app.UseApiExceptionHandler(...);   // stays first
    /// app.UseSberpLocalization();        // before routing / controllers
    /// </code>
    /// </summary>
    public static class LocalizationExtensions
    {
        public static readonly CultureInfo[] SupportedUICultures =
        {
            new(SberpLanguage.English),
            new(SberpLanguage.Arabic)
        };

        /// <summary>.resx files live in the service's Resources folder (Resources/Messages.resx, Messages.ar.resx).</summary>
        public static IServiceCollection AddSberpLocalization(this IServiceCollection services)
            => services.AddLocalization(o => o.ResourcesPath = "Resources");

        public static IApplicationBuilder UseSberpLocalization(this IApplicationBuilder app)
            => app.UseRequestLocalization(CreateOptions(CultureInfo.CurrentCulture));

        /// <summary>The options, public so the unit tests can check the culture rules.</summary>
        public static RequestLocalizationOptions CreateOptions(CultureInfo formattingCulture)
        {
            var options = new RequestLocalizationOptions
            {
                // Formatting culture: always the server's. UI culture: en (default) or ar.
                DefaultRequestCulture = new RequestCulture(formattingCulture, SupportedUICultures[0]),
                SupportedCultures = new[] { formattingCulture },
                SupportedUICultures = SupportedUICultures,
                FallBackToParentUICultures = true,
                ApplyCurrentCultureToResponseHeaders = false
            };

            options.RequestCultureProviders = new List<IRequestCultureProvider>
            {
                // ?ui-culture=ar (manual testing)
                new QueryStringRequestCultureProvider { QueryStringKey = "ui-culture", UIQueryStringKey = "ui-culture" },
                // sberp_lang=ar cookie set by the web app's language switcher
                new CustomRequestCultureProvider(context =>
                {
                    var value = context.Request.Cookies[SberpLanguage.CookieName];
                    return Task.FromResult(SberpLanguage.IsSupported(value)
                        ? new ProviderCultureResult(value!.ToLowerInvariant())
                        : null);
                }),
                // Accept-Language: ar (sent by the web and mobile apps on every call)
                new AcceptLanguageHeaderRequestCultureProvider()
            };
            return options;
        }
    }
}
