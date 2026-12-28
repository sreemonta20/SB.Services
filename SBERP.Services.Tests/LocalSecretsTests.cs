using Microsoft.Extensions.Configuration;
using SBERP.Shared.Extensions;
using Xunit;

namespace SBERP.Services.Tests;

public sealed class LocalSecretsTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("sberp-secrets-").FullName;
    private readonly string _project;

    public LocalSecretsTests()
    {
        _project = Directory.CreateDirectory(Path.Combine(_root, "Repo", "App")).FullName;
        File.WriteAllText(Path.Combine(_project, "appsettings.json"),
            """{ "Jwt": { "Key": "", "Issuer": "file" }, "List": [ { "Cs": "" }, { "Cs": "" } ] }""");
    }

    public void Dispose() => Directory.Delete(_root, true);

    private void WriteSecrets(string json)
    {
        var dir = Directory.CreateDirectory(Path.Combine(_root, "Docs", "Secrets")).FullName;
        File.WriteAllText(Path.Combine(dir, "App.json"), json);
    }

    private IConfigurationRoot Build(string? overrideKey = null)
    {
        var builder = new ConfigurationBuilder().SetBasePath(_project).AddJsonFile("appsettings.json");
        if (overrideKey is not null)
            builder.AddInMemoryCollection(new Dictionary<string, string?> { ["Jwt:Key"] = overrideKey });
        return builder.AddLocalSecrets(_project, "App").Build();
    }

    [Fact]
    public void Local_file_overrides_appsettings_including_array_items()
    {
        WriteSecrets("""{ "Jwt:Key": "local", "List:1:Cs": "second" }""");
        var config = Build();
        Assert.Equal("local", config["Jwt:Key"]);
        Assert.Equal("file", config["Jwt:Issuer"]);
        Assert.Equal("", config["List:0:Cs"]);
        Assert.Equal("second", config["List:1:Cs"]);
    }

    [Fact]
    public void Later_sources_such_as_environment_variables_still_win()
    {
        WriteSecrets("""{ "Jwt:Key": "local" }""");
        Assert.Equal("server", Build("server")["Jwt:Key"]);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("*****", false)]
    [InlineData("a-real-key", true)]
    public void Masked_or_empty_values_are_not_real_secrets(string? value, bool expected) =>
        Assert.Equal(expected, LocalSecretsExtensions.IsRealSecret(value));

    [Fact]
    public void Missing_file_is_ignored() => Assert.Equal("", Build()["Jwt:Key"]);
}
