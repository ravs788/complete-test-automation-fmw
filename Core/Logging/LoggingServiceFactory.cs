using System.Collections.Concurrent;
using Core.Composition;
using Core.Logging.Files;

namespace Core.Logging;

/// <summary>
/// Creates loggers with the provider selected in <c>providers.json</c> (<c>Logging</c>), from the providers registered
/// with <see cref="Framework"/> (R40). Falls back to console if the selected provider isn't registered or is unavailable.
/// </summary>
public static class LoggingServiceFactory
{
    private static readonly ConcurrentDictionary<string, Lazy<ILoggingService>> _loggers = new();

    /// <summary>
    /// Returns the logger for <paramref name="indexFormat"/>, created on first use with the configured provider and
    /// then reused for the rest of the test run (the services are thread-safe). Every line also goes to the run log
    /// file (R66) unless <c>File.Enabled</c> is false in <c>logging-config.json</c>.
    /// </summary>
    public static ILoggingService CreateLogger(string indexFormat) =>
        _loggers.GetOrAdd(indexFormat, format => new Lazy<ILoggingService>(() =>
        {
            // Open the run log first, so a provider fallback reported while creating the logger is in the file too.
            var runLog = RunLog.Current;
            var logger = Create(Framework.Providers, Framework.Settings.Logging, LoggingConfigProvider.Current, format);
            return WithRunLog(logger, runLog, format);
        })).Value;

    /// <summary>Wraps <paramref name="logger"/> so its lines are also written to <paramref name="runLog"/> (unchanged when it's null).</summary>
    public static ILoggingService WithRunLog(ILoggingService logger, RunLogFile? runLog, string indexFormat) =>
        runLog is null ? logger : new FileLoggingService(logger, runLog, FileLoggingService.CategoryFor(indexFormat));

    /// <summary>
    /// Creates a logger with the provider called <paramref name="provider"/>; if it isn't registered or can't be used
    /// (e.g. Elasticsearch unreachable), says so once and uses console.
    /// </summary>
    public static ILoggingService Create(ProviderRegistry registry, string provider, LoggingConfig cfg, string indexFormat)
    {
        provider = (provider ?? string.Empty).Trim();
        if (provider.Length > 0 && !IsConsole(provider))
        {
            if (!registry.TryGet<ILoggingProviderFactory>(provider, out var selected))
            {
                ProviderFallback.Report(provider, "no such provider", "console");
            }
            else if (selected.TryCreate(cfg, indexFormat, out var service, out var reason))
            {
                return service;
            }
            else
            {
                ProviderFallback.Report(provider, reason, "console");
            }
        }

        if (registry.TryGet<ILoggingProviderFactory>("console", out var console) &&
            console.TryCreate(cfg, indexFormat, out var consoleService, out _))
        {
            return consoleService;
        }

        // Last resort, in case the console provider was not registered.
        var fallback = new Console.ConsoleLoggingService();
        fallback.Configure(indexFormat);
        return fallback;
    }

    private static bool IsConsole(string provider) => string.Equals(provider, "console", StringComparison.OrdinalIgnoreCase);
}
