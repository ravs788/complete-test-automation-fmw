namespace Core.Configuration;

/// <summary>
/// Thread-safe, lazily loaded <see cref="TestSettings"/>: <c>testsettings.json</c> (test output directory), then
/// <c>TESTS_*</c> environment variables (e.g. <c>TESTS_RestfulBooker__Password</c>), then the aliases
/// <c>BROWSER</c>, <c>HEADLESS</c> and <c>TRACE</c>. See <see cref="SettingsLoader"/>.
/// </summary>
public static class ConfigurationProvider
{
    public const string FileName = "testsettings.json";
    public const string EnvPrefix = "TESTS_";

    private static readonly Dictionary<string, string> Aliases = new()
    {
        ["BROWSER"] = "Browser",
        ["HEADLESS"] = "Headless",
        ["TRACE"] = "Trace",
    };

    private static readonly Lazy<TestSettings> _lazySettings = new(
        Load<TestSettings>,
        LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>Loads a suite-owned schema with the standard framework file and environment conventions.</summary>
    public static T Load<T>() where T : class, new() =>
        SettingsLoader.Load<T>(AppContext.BaseDirectory, FileName, EnvPrefix, Aliases);

    public static TestSettings Current => _lazySettings.Value;
}
