namespace Core.Configuration;

/// <summary>
/// Reusable browser and resilience settings. Loaded from <c>testsettings.json</c> in the test output
/// directory by <see cref="ConfigurationProvider"/>; the defaults below apply when a value is missing.
/// </summary>
public record TestSettings
{
    /// <summary>chromium (bundled), chrome, msedge (installed browsers), firefox or webkit. Env override: BROWSER.</summary>
    public string Browser { get; init; } = "chromium";

    /// <summary>Env override: HEADLESS=false to watch the browser.</summary>
    public bool Headless { get; init; } = true;

    public float DefaultTimeoutMs { get; init; } = 30_000f;

    /// <summary>
    /// Playwright trace recording: <c>off</c>, <c>on-failure</c> (attach the trace to Allure when a test fails) or
    /// <c>on</c> (attach it for every test). Env override: TRACE.
    /// </summary>
    public string Trace { get; init; } = TraceModes.OnFailure;

    /// <summary>Retries for transient failures (API 5xx/network, navigation, UI glitches). Env: TESTS_Resilience__Http__MaxRetries, …</summary>
    public ResilienceSettings Resilience { get; init; } = new();
}
