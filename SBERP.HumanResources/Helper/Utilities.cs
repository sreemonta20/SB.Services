using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SBERP.HumanResources.Models.Configuration;
using SBERP.HumanResources.Models.Response;
using SBERP.HumanResources.Persistence;
using SBERP.HumanResources.Service;
using System.Data;
using System.Net;

namespace SBERP.HumanResources.Helper
{
    /// <summary>
    /// Static helpers used across HR services. Same shape as
    /// SBERP.Security.Helper.Utilities so devs jumping between services
    /// don't lose their place.
    /// </summary>
    public static class Utilities
    {
        public static bool IsNull<T>(T? obj) => obj == null;

        public static bool IsNull<T>(List<T>? list) => list == null || list.Count == 0;

        public static bool IsNotNull<T>(T? obj) => obj != null;

        public static bool IsNullOrEmptyOrWhiteSpace(string? value)
            => string.IsNullOrWhiteSpace(value ?? string.Empty);

        /// <summary>
        /// Value to store for an optional Arabic twin field (NameAr, TitleAr, DescriptionAr, …).
        /// <paramref name="incoming"/> null = the client did not send the field (an older client): keep
        /// <paramref name="current"/>; blank = clear it; otherwise the trimmed text.
        /// </summary>
        public static string? Twin(string? incoming, string? current = null)
            => incoming == null ? current : (string.IsNullOrWhiteSpace(incoming) ? null : incoming.Trim());

        /// <summary>
        /// SP JSON passed through as JObject/JArray keeps the SQL column casing
        /// (PascalCase); typed DTOs are camelCased by the serializer. Normalise raw
        /// JSON so every endpoint returns the same camelCase contract to the SPA.
        /// </summary>
        public static object? CamelCaseJson(object? value)
        {
            if (value is not JToken token) return value;
            return Camel(token);

            static JToken Camel(JToken t) => t switch
            {
                JObject o => new JObject(o.Properties().Select(p =>
                    new JProperty(p.Name.Length > 0 ? char.ToLowerInvariant(p.Name[0]) + p.Name[1..] : p.Name, Camel(p.Value)))),
                JArray a => new JArray(a.Select(Camel)),
                _ => t.DeepClone()
            };
        }

        /// <summary>Parse an optional id coming from the SPA ("" / null / bad text → null).</summary>
        public static Guid? ToGuid(string? value)
            => Guid.TryParse(value, out var g) && g != Guid.Empty ? g : null;

        /// <summary>
        /// Detect SQL Server unique-key violation (2601 / 2627). Useful when
        /// catching DbUpdateException on Employee Code, Department Code, etc.
        /// </summary>
        public static bool IsUniqueViolation(DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sqlEx)
                return sqlEx.Number == 2601 || sqlEx.Number == 2627;
            return false;
        }

        /// <summary>
        /// Detect SQL Server FK violation (547) — used when a delete is blocked
        /// because child rows still exist (e.g. employees in a department).
        /// </summary>
        public static bool IsForeignKeyViolation(DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sqlEx)
                return sqlEx.Number == 547;
            return false;
        }

        /// <summary>
        /// The <paramref name="message"/> of Fail / Ok / Warn is a message code (or a ConstantSupplier
        /// constant, whose English text maps to its code): the response carries the code in MessageCode and
        /// the text in the request language (Accept-Language) in Message. Free text passes through unchanged.
        /// </summary>
        public static DataResponse Fail(string message, int code = (int)HttpStatusCode.BadRequest,
                                        object? result = null)
            => Build(false, message, Enum.EnumResponseType.Error, code, result);

        public static DataResponse Ok(string message, object? result = null,
                                      int code = (int)HttpStatusCode.OK)
            => Build(true, message, Enum.EnumResponseType.Success, code, result);

        public static DataResponse Warn(string message, object? result = null,
                                        int code = (int)HttpStatusCode.BadRequest)
            => Build(false, message, Enum.EnumResponseType.Warning, code, result);

        /// <summary>Warning whose text has {0}… placeholders (e.g. HEADCOUNT_BELOW_FILLED).</summary>
        public static DataResponse WarnFormat(string messageCode, params object?[] args)
        {
            var r = Build(false, messageCode, Enum.EnumResponseType.Warning, (int)HttpStatusCode.BadRequest, null);
            r.Message = HrMessages.Format(messageCode, null, args);
            return r;
        }

        private static DataResponse Build(bool success, string? message, Enum.EnumResponseType type, int code, object? result)
        {
            var (messageCode, text) = HrMessages.Resolve(message);
            return new()
            {
                Success = success,
                Message = text,
                MessageCode = messageCode,
                MessageType = type,
                ResponseCode = code,
                Result = CamelCaseJson(result)
            };
        }

        public static DataResponse Exception(Exception ex, IHRLogService log,
                                             string apiName)
        {
            log.LogError(string.Format(ConstantSupplier.LOG_API_EXCEPTION,
                apiName, JsonConvert.SerializeObject(ex.Message, Formatting.Indented)));
            log.LogError(ex.ToString());
            var (messageCode, text) = HrMessages.Resolve(nameof(ConstantSupplier.UNEXPECTED_ERROR_MSG));
            return new DataResponse
            {
                Success = false,
                Message = text, // ex.Message can name tables, servers and users
                MessageCode = messageCode,
                MessageType = Enum.EnumResponseType.Error,
                ResponseCode = (int)HttpStatusCode.InternalServerError,
                Result = null
            };
        }

        public static void RegisterDatabase(IServiceCollection services, AppSettings? appSettings)
        {
            var cs = appSettings?.ConnectionStrings;
            switch (appSettings?.AppDB)
            {
                case ConstantSupplier.SQLSERVER:
                    services.AddDbContext<HumanResourcesDBContext>(options =>
                        options.UseSqlServer(cs?.HRSqlConnectionString));
                    services.AddTransient<IDbConnection>(_ =>
                        new SqlConnection(cs?.HRSqlConnectionString));
                    break;

                default:
                    services.AddDbContext<HumanResourcesDBContext>(options =>
                        options.UseSqlServer(cs?.HRDefaultConnectionString));
                    services.AddTransient<IDbConnection>(_ =>
                        new SqlConnection(cs?.HRDefaultConnectionString));
                    break;
            }
        }
    }
}
