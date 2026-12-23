using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SBERP.HumanResources.Persistence;
using System.Data.Common;

namespace SBERP.HumanResources.Helper
{
    /// <summary>
    /// Thin ADO helpers over the EF connection, shared by the HR sub-modules:
    /// JSON-scalar SP reads, the RowsAffected/Message reader used by the
    /// transactional workflow SPs, and the PREFIX-0001 code generator.
    /// </summary>
    public static class AdoHelper
    {
        /// <summary>Non-paging SPs that accept @Lang; every *PagingWithSearch SP takes it through PagingHelper.</summary>
        public static readonly HashSet<string> LangAwareSps = new(StringComparer.OrdinalIgnoreCase)
        {
            ConstantSupplier.SP_GET_APPLICATIONS_BY_POSTING, ConstantSupplier.SP_GET_INTERVIEWS_BY_APPLICATION,
            ConstantSupplier.SP_GET_POSITION_ORG_TREE, ConstantSupplier.SP_GET_HOLIDAY_DATES_BY_CALENDAR,
            ConstantSupplier.SP_GET_ONBOARDING_TASKS, ConstantSupplier.SP_GET_ACCEPTED_OFFERS_AWAITING_ONB,
            ConstantSupplier.SP_GET_EMPLOYEE_LEAVE_BALANCES, ConstantSupplier.SP_GET_EMPLOYEE_ROSTER,
            ConstantSupplier.SP_GET_MONTHLY_ATTENDANCE_SUMMARY, ConstantSupplier.SP_GET_PAYSLIPS_BY_RUN,
            ConstantSupplier.SP_GET_EMPLOYEE_INITIAL_DATA
        };

        /// <summary>EXEC an SP that returns one JSON scalar (FOR JSON …, assigned to a variable).</summary>
        public static async Task<string?> ScalarSpAsync(HumanResourcesDBContext ctx, string sp,
            params (string name, object? value)[] ps)
        {
            using var cmd = await CreateCommandAsync(ctx, sp, ps);
            var result = await cmd.ExecuteScalarAsync();
            return result == null || result is DBNull ? null : result.ToString();
        }

        /// <summary>EXEC a workflow SP whose first row carries RowsAffected + Message.</summary>
        public static async Task<(int rows, string msg)> StatusSpAsync(HumanResourcesDBContext ctx, string sp,
            params (string name, object? value)[] ps)
        {
            using var cmd = await CreateCommandAsync(ctx, sp, ps);
            using var reader = await cmd.ExecuteReaderAsync();
            return await ReadStatusAsync(reader);
        }

        /// <summary>
        /// RowsAffected + message of the first row of a workflow SP. The message is the MessageCode (with its
        /// MessageArgs) when the SP returns one, so Utilities.Ok/Warn can localize it; otherwise the Message text.
        /// </summary>
        public static async Task<(int rows, string msg)> ReadStatusAsync(DbDataReader reader)
        {
            if (!await reader.ReadAsync()) return (0, ConstantSupplier.FAILED_MSG);
            return (Convert.ToInt32(reader["RowsAffected"]), ReadMessage(reader) ?? ConstantSupplier.FAILED_MSG);
        }

        /// <summary>Same as <see cref="StatusSpAsync"/>, plus one extra column when the SP returns it.</summary>
        public static async Task<(int rows, string msg, string? extra)> StatusSpWithExtraAsync(HumanResourcesDBContext ctx, string sp, string? extraColumn,
            params (string name, object? value)[] ps)
        {
            using var cmd = await CreateCommandAsync(ctx, sp, ps);
            using var reader = await cmd.ExecuteReaderAsync();
            if (!await reader.ReadAsync())
                return (0, ConstantSupplier.FAILED_MSG, null);

            string? extra = null;
            if (extraColumn != null && Enumerable.Range(0, reader.FieldCount).Any(i => reader.GetName(i).Equals(extraColumn, StringComparison.OrdinalIgnoreCase)))
                extra = await reader.IsDBNullAsync(reader.GetOrdinal(extraColumn)) ? null : reader[extraColumn].ToString();
            return (Convert.ToInt32(reader["RowsAffected"]), ReadMessage(reader) ?? ConstantSupplier.FAILED_MSG, extra);
        }

        /// <summary>
        /// The message of a workflow SP row: its MessageCode column when the SP returns one (localized later by
        /// Utilities.Ok/Warn through HrMessages, with MessageArgs packed in), otherwise the English Message text.
        /// </summary>
        public static string? ReadMessage(System.Data.Common.DbDataReader reader)
        {
            for (int i = 0; i < reader.FieldCount; i++)
                if (reader.GetName(i).Equals("MessageCode", StringComparison.OrdinalIgnoreCase) && !reader.IsDBNull(i))
                {
                    var code = reader.GetValue(i)?.ToString();
                    if (!HrMessages.IsCode(code)) break;
                    // a CATCH block's SQL error is not shown to the caller (generic SP_ERROR text): keep it in the log
                    if (code == nameof(ConstantSupplier.SP_ERROR))
                        Serilog.Log.Error("Stored procedure error: {SqlError}", ReadColumn(reader, "Message"));
                    // counts for texts like "Payroll processed for {0} employee(s)." come in MessageArgs ("12" or "3|5")
                    for (int j = 0; j < reader.FieldCount; j++)
                        if (reader.GetName(j).Equals("MessageArgs", StringComparison.OrdinalIgnoreCase) && !reader.IsDBNull(j))
                            return HrMessages.Pack(code!, reader.GetValue(j)?.ToString());
                    return code;
                }
            return ReadColumn(reader, "Message");
        }

        private static string? ReadColumn(System.Data.Common.DbDataReader reader, string name)
        {
            for (int i = 0; i < reader.FieldCount; i++)
                if (reader.GetName(i).Equals(name, StringComparison.OrdinalIgnoreCase))
                    return reader.IsDBNull(i) ? null : reader.GetValue(i)?.ToString();
            return null;
        }

        /// <summary>Next code for PREFIX-0001 style business keys from the codes already used.</summary>
        public static string NextCode(string prefix, IEnumerable<string?> existing)
        {
            int max = existing
                .Where(c => c != null && c.StartsWith(prefix + "-"))
                .Select(c => int.TryParse(c!.Substring(prefix.Length + 1), out var n) ? n : 0)
                .DefaultIfEmpty(0).Max();
            return $"{prefix}-{(max + 1):D4}";
        }

        private static async Task<DbCommand> CreateCommandAsync(HumanResourcesDBContext ctx, string sp,
            (string name, object? value)[] ps)
        {
            var conn = ctx.Database.GetDbConnection();
            if (conn.State != System.Data.ConnectionState.Open) await conn.OpenAsync();
            var cmd = conn.CreateCommand();
            // enlist in the ambient EF transaction when the caller opened one
            var tx = ctx.Database.CurrentTransaction?.GetDbTransaction();
            if (tx != null) cmd.Transaction = tx;
            // list/lookup SPs that sort by the display name take @Lang (Arabic sort when "ar")
            if (LangAwareSps.Contains(sp) && !ps.Any(p => p.name.Equals("@Lang", StringComparison.OrdinalIgnoreCase)))
                ps = ps.Append(("@Lang", (object?)SBERP.Shared.Localization.SberpLanguage.Current)).ToArray();
            cmd.CommandText = ps.Length == 0
                ? $"EXEC dbo.{sp}"
                : $"EXEC dbo.{sp} " + string.Join(", ", ps.Select((p, i) => $"{p.name}=@p{i}"));
            for (int i = 0; i < ps.Length; i++)
            {
                var p = cmd.CreateParameter();
                p.ParameterName = $"@p{i}";
                p.Value = ps[i].value ?? DBNull.Value;
                cmd.Parameters.Add(p);
            }
            return cmd;
        }
    }
}
