using Core.Configuration;

namespace Tests.Configuration;

/// <summary>Application configuration owned by this test suite, extending the reusable framework options.</summary>
public sealed record SuiteSettings : TestSettings
{
    public WebAppSettings TodoMvc { get; init; } = new() { BaseUrl = "https://demo.playwright.dev/todomvc/" };
    public WebAppSettings SauceDemo { get; init; } = new() { BaseUrl = "https://www.saucedemo.com/" };
    public ApiSettings RestfulBooker { get; init; } = new() { BaseUrl = "https://restful-booker.herokuapp.com/" };
}
