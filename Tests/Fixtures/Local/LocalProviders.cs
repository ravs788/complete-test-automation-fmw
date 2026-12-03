using Core.Http;
using Core.Http.Playwright;
using Core.Ui;
using Core.Ui.Playwright;
using Core.Ui.Selenium;

namespace Tests.Fixtures.Local;

internal static class LocalProviders
{
    public static IHttpTransportFactory Http(string name) => name switch
    {
        "httpclient" => new HttpClientTransportFactory(),
        "playwright" => new PlaywrightHttpTransportFactory(),
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown HTTP provider.")
    };

    public static IUiDriverFactory Ui(string name) => name switch
    {
        "playwright" => new PlaywrightUiDriverFactory(),
        "selenium" => new SeleniumUiDriverFactory(),
        _ => throw new ArgumentOutOfRangeException(nameof(name), name, "Unknown UI provider.")
    };
}
