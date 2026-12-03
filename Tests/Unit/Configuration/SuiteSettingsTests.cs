using Core.Configuration;
using Tests.Configuration;

namespace Tests.Unit.Configuration;

public class SuiteSettingsTests
{
    [Fact]
    public void Load_Should_BindFrameworkAndApplicationOptions_WithEnvironmentPrecedence()
    {
        // Arrange
        var directory = Directory.CreateTempSubdirectory("suite-settings-").FullName;
        var prefix = $"SUITE_{Guid.NewGuid():N}_";
        try
        {
            File.WriteAllText(Path.Combine(directory, "settings.json"),
                """{ "Browser": "firefox", "DefaultTimeoutMs": 1234, "SauceDemo": { "BaseUrl": "https://example.test/from-json" } }""");
            Environment.SetEnvironmentVariable(prefix + "SauceDemo__BaseUrl", "https://example.test/from-env");

            // Act
            var settings = SettingsLoader.Load<SuiteSettings>(directory, "settings.json", prefix);

            // Assert
            Assert.Equal("firefox", settings.Browser);
            Assert.Equal(1234f, settings.DefaultTimeoutMs);
            Assert.Equal("https://example.test/from-env", settings.SauceDemo.BaseUrl);
            Assert.Equal("https://demo.playwright.dev/todomvc/", settings.TodoMvc.BaseUrl);
        }
        finally
        {
            Environment.SetEnvironmentVariable(prefix + "SauceDemo__BaseUrl", null);
            Directory.Delete(directory, recursive: true);
        }
    }
}
