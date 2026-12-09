using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Chromium;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace Core.Ui.Selenium;

/// <summary>
/// Launches browsers with Selenium (<c>selenium</c>): <c>chrome</c> / <c>chromium</c> (installed Chrome),
/// <c>msedge</c> and <c>firefox</c>; Selenium Manager finds or downloads the matching driver. Selenium has no isolated
/// browser contexts, so every session is a new browser.
/// </summary>
public sealed class SeleniumUiDriverFactory : IUiDriverFactory
{
    public Task<IUiDriver> LaunchAsync(UiLaunchOptions options) => Task.FromResult<IUiDriver>(new SeleniumUiDriver(options));
}

public sealed class SeleniumUiDriver(UiLaunchOptions launch) : IUiDriver
{
    public Task<IUiSession> NewSessionAsync(UiSessionOptions options)
    {
        var driver = WebDriverErrors.Run($"start {launch.Browser}", () => Start(launch));
        return Task.FromResult<IUiSession>(new WebDriverUiSession(driver, options));
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    private static IWebDriver Start(UiLaunchOptions launch)
    {
        switch (launch.Browser.ToLowerInvariant())
        {
            case "chrome" or "chromium":
                return new ChromeDriver(Chromium(new ChromeOptions(), launch.Headless));
            case "msedge" or "edge":
                return new EdgeDriver(Chromium(new EdgeOptions(), launch.Headless));
            case "firefox":
                return new FirefoxDriver(Firefox(launch.Headless));
            default:
                throw new UiException($"Browser '{launch.Browser}' isn't available with the Selenium driver; use chrome, msedge or firefox.");
        }
    }

    /// <summary>
    /// Options for Chrome and Edge. Selenium starts the installed browser with its password manager on, so after a
    /// login with a well-known demo password Chrome shows "Change your password" (breach warning) or "Save password?",
    /// which covers the page and makes the next steps time out. Both prompts are turned off.
    /// </summary>
    internal static T Chromium<T>(T options, bool headless) where T : ChromiumOptions
    {
        options.AddArgument("--window-size=1280,800");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);
        options.AddUserProfilePreference("profile.password_manager_leak_detection", false);
        // Chromium keeps only the last --disable-features switch, so add any other feature to this one list.
        options.AddArgument("--disable-features=PasswordLeakDetection");
        if (headless)
        {
            options.AddArgument("--headless=new");
        }
        return options;
    }

    /// <summary>Options for Firefox, with its "Save login?" prompt and breach alerts turned off, as for Chromium.</summary>
    internal static FirefoxOptions Firefox(bool headless)
    {
        var options = new FirefoxOptions();
        options.SetPreference("signon.rememberSignons", false);
        options.SetPreference("signon.management.page.breach-alerts.enabled", false);
        if (headless)
        {
            options.AddArgument("-headless");
        }
        return options;
    }
}
