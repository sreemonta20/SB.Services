using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json;

namespace SBERP.Shared.Extensions
{
    /// <summary>
    /// Loads passwords and keys from a local file that is never in Git: Docs\Secrets\{appName}.json,
    /// looked for in the folders above the project (SB.Web\Docs\Secrets on the development laptop), or
    /// in the folder named by the environment variable SBERP_SECRETS_DIR. Keys are written flat, e.g.
    /// "AppSettings:JWT:Key". The file is optional: on a server use environment variables or Key Vault.
    /// </summary>
    public static class LocalSecretsExtensions
    {
        public const string DirectoryVariable = "SBERP_SECRETS_DIR";

        /// <summary>
        /// Adds the file straight after the last JSON source, so it overrides appsettings.json while
        /// environment variables, command-line arguments and Key Vault still win.
        /// </summary>
        public static IConfigurationBuilder AddLocalSecrets(this IConfigurationBuilder builder, string basePath, string appName)
        {
            var file = FindFile(basePath, appName);
            if (file is null)
                return builder;

            var source = new JsonConfigurationSource { Path = file, Optional = false, ReloadOnChange = false };
            source.ResolveFileProvider();

            int index = 0;
            for (int i = 0; i < builder.Sources.Count; i++)
                if (builder.Sources[i] is JsonConfigurationSource)
                    index = i + 1;
            builder.Sources.Insert(index, source);
            return builder;
        }

        /// <summary>False for an empty value and for the ***** shown in the appsettings.json files in Git.</summary>
        public static bool IsRealSecret(string? value) => !string.IsNullOrWhiteSpace(value?.Trim('*', ' '));

        private static string? FindFile(string basePath, string appName)
        {
            var fileName = appName + ".json";
            var configured = Environment.GetEnvironmentVariable(DirectoryVariable);
            if (!string.IsNullOrWhiteSpace(configured))
            {
                // Named explicitly, so a missing file is a mistake: say so instead of starting without passwords.
                var path = Path.GetFullPath(Path.Combine(configured, fileName));
                return File.Exists(path) ? path
                    : throw new FileNotFoundException($"{DirectoryVariable} is set but the file does not exist.", path);
            }

            for (var dir = new DirectoryInfo(Path.GetFullPath(basePath)); dir is not null; dir = dir.Parent)
            {
                var path = Path.Combine(dir.FullName, "Docs", "Secrets", fileName);
                if (File.Exists(path))
                    return path;
            }
            return null;
        }
    }
}
