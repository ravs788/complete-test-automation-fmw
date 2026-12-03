using Core.Configuration;

namespace Tests.Configuration;

/// <summary>Cached application settings, using the same file, aliases and environment precedence as Core.</summary>
public static class SuiteConfigurationProvider
{
    private static readonly Lazy<SuiteSettings> Settings = new(ConfigurationProvider.Load<SuiteSettings>);
    public static SuiteSettings Current => Settings.Value;
}
