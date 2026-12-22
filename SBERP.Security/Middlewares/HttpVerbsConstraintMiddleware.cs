using Newtonsoft.Json;
using SBERP.Security.Helper;
using SBERP.Shared.Localization;
using SBERP.Security.Models.Response;
using System.Net;

namespace SBERP.Security.Middlewares
{
    public class HttpVerbsConstraintMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly HashSet<string> _allowedMethods;

        public HttpVerbsConstraintMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;

            var verbs = configuration.GetSection("AllowedHttpVerbs").Get<List<string>>() ?? new List<string>();
            _allowedMethods = new HashSet<string>(verbs, StringComparer.OrdinalIgnoreCase);
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!_allowedMethods.Contains(context.Request.Method))
            {
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.MethodNotAllowed;

                var response = SecurityText.Response(false, nameof(ConstantSupplier.HTTP_METHOD_NOT_ALLOWED_MSG),
                    SBERP.Security.Enum.EnumResponseType.Error, (int)HttpStatusCode.MethodNotAllowed);
                SecurityText.Localize(response, SberpLanguage.For(context));

                await context.Response.WriteAsync(JsonConvert.SerializeObject(response));
                return;
            }

            await _next(context);
        }
    }
}
