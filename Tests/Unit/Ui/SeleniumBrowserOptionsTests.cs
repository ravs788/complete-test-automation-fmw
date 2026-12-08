using System.Text.Json;
using Core.Ui.Selenium;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Chromium;
using OpenQA.Selenium.Edge;

namespace Tests.Unit.Ui;

public class SeleniumBrowserOptionsTests
{
    public static TheoryData<string, bool> Chromium => new()
    {
        { "chrome", false }, { "chrome", true }, { "msedge", false }, { "msedge", true },
    };

    [Theory]
    [MemberData(nameof(Chromium))]
    public void Chromium_Should_TurnOffPasswordPrompts(string browser, bool headless)
    {
        // Arrange
        ChromiumOptions options = browser == "chrome" ? new ChromeOptions() : new EdgeOptions();

        // Act
        var configured = SeleniumUiDriver.Chromium(options, headless);
        var json = VendorOptions(configured, configured.CapabilityName);

        // Assert: no "Change your password" breach warning or "Save password?" prompt can cover the page (R99).
        var prefs = json.GetProperty("prefs");
        Assert.False(prefs.GetProperty("credentials_enable_service").GetBoolean());
        Assert.False(prefs.GetProperty("profile.password_manager_enabled").GetBoolean());
        Assert.False(prefs.GetProperty("profile.password_manager_leak_detection").GetBoolean());
        var args = json.GetProperty("args").EnumerateArray().Select(a => a.GetString()).ToList();
        Assert.Single(args, a => a!.StartsWith("--disable-features=", StringComparison.Ordinal));
        Assert.Contains("--disable-features=PasswordLeakDetection", args);
        Assert.Equal(headless, args.Contains("--headless=new"));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Firefox_Should_TurnOffPasswordPrompts(bool headless)
    {
        // Arrange
        // Act
        var configured = SeleniumUiDriver.Firefox(headless);
        var json = VendorOptions(configured, "moz:firefoxOptions");

        // Assert: no "Save login?" prompt or breach alert (R99).
        var prefs = json.GetProperty("prefs");
        Assert.False(prefs.GetProperty("signon.rememberSignons").GetBoolean());
        Assert.False(prefs.GetProperty("signon.management.page.breach-alerts.enabled").GetBoolean());
        var args = json.TryGetProperty("args", out var a) ? a.EnumerateArray().Select(x => x.GetString()).ToList() : [];
        Assert.Equal(headless, args.Contains("-headless"));
    }

    /// <summary>The browser-specific options object, as sent to the driver.</summary>
    private static JsonElement VendorOptions(DriverOptions options, string capabilityName) =>
        JsonDocument.Parse(JsonSerializer.Serialize(options.ToCapabilities().GetCapability(capabilityName))).RootElement;
}
