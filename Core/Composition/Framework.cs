using Core.Configuration;
using Core.Http;
using Core.Logging;
using Core.Logging.Files;
using Core.Reporting;
using Core.Resilience;
using Core.Security;
using Core.Ui;

namespace Core.Composition;

/// <summary>
/// The composition root (R40). A test project calls <see cref="Configure(IFrameworkPlugin[])"/> once from its
/// <c>TestRunSetup</c> module initializer with the plugins of the adapters it references; the provider for each
/// contract is then chosen by name from <c>providers.json</c>. Code that runs without <c>Configure</c> (e.g. unit
/// tests) gets the built-in providers only.
/// </summary>
public static class Framework
{
    private static readonly object Gate = new();
    private static readonly RunInitialization Initialization = new();
    private static readonly RunStart TestRunStart = new();
    private static ProviderRegistry? _registry;
    private static ProvidersSettings _settings = new();
    private static ITestReporter? _reporter;

    /// <summary>The registered providers (built-ins only if <see cref="Configure(IFrameworkPlugin[])"/> wasn't called).</summary>
    public static ProviderRegistry Providers
    {
        get
        {
            lock (Gate)
            {
                return _registry ??= CreateRegistry([]);
            }
        }
    }

    /// <summary>The provider selection in use.</summary>
    public static ProvidersSettings Settings
    {
        get
        {
            lock (Gate)
            {
                return _settings;
            }
        }
    }

    /// <summary>The test reporter selected in <c>providers.json</c> (console if it isn't registered, or before <c>Configure</c>).</summary>
    public static ITestReporter Reporter
    {
        get
        {
            lock (Gate)
            {
                return _reporter ??= ResolveReporter(_registry ??= CreateRegistry([]), _settings.Reporting);
            }
        }
    }

    /// <summary>
    /// Begins the run on the selected reporter (e.g. clears the previous run's results) the first time it's called;
    /// later calls do nothing. Called where a run's tests start executing: the test fixtures and base classes, and
    /// <c>TestRunner</c>. Test discovery reaches none of them, so it doesn't clear results (R75). A failure is logged
    /// as a warning and never fails a test.
    /// </summary>
    public static void BeginRunOnce() => TestRunStart.BeginOnce(
        () => Reporter,
        ex =>
        {
            var message = DiagnosticRedactor.Redact($"[Report] Could not clear the previous run's results; the report may include them: {ex.Message}");
            System.Console.WriteLine(message);
            RunLog.Write("WARN", "framework", message);
        });

    /// <summary>The HTTP transport factory selected in <c>providers.json</c>; fails listing the registered names if it isn't registered.</summary>
    public static IHttpTransportFactory HttpTransports => Providers.Get<IHttpTransportFactory>(ProviderKinds.Http, Settings.Http);

    /// <summary>The retry policy factory selected in <c>providers.json</c>; fails listing the registered names if it isn't registered.</summary>
    public static IRetryPolicyFactory Retries => Providers.Get<IRetryPolicyFactory>(ProviderKinds.Resilience, Settings.Resilience);

    /// <summary>The UI driver factory selected in <c>providers.json</c>; fails listing the registered names if it isn't registered.</summary>
    public static IUiDriverFactory UiDrivers => Providers.Get<IUiDriverFactory>(ProviderKinds.Ui, Settings.Ui);

    /// <summary>The mobile UI driver factory selected in <c>providers.json</c> (<c>"MobileUi"</c>).</summary>
    public static IUiDriverFactory MobileUiDrivers => Providers.Get<IUiDriverFactory>(ProviderKinds.MobileUi, Settings.MobileUi);

    /// <summary>Registers the built-in providers plus <paramref name="plugins"/>, using the selection from <c>providers.json</c>.</summary>
    public static ProviderRegistry Configure(params IFrameworkPlugin[] plugins) =>
        Configure(ProvidersConfigProvider.Current, plugins);

    /// <summary>
    /// Registers the built-in providers plus <paramref name="plugins"/>, applies <paramref name="settings"/> (the secret
    /// providers are wired into <see cref="SettingsLoader.SecretProvider"/> straight away), and prints the selection once.
    /// Call once per process, before creating fixtures or resolving services; subsequent calls are rejected.
    /// </summary>
    /// <exception cref="InvalidOperationException">Configuration already succeeded, or a selected secret provider cannot be created.</exception>
    public static ProviderRegistry Configure(ProvidersSettings settings, params IFrameworkPlugin[] plugins) =>
        Initialization.Initialize(() => ConfigureRun(settings, plugins));

    private static ProviderRegistry ConfigureRun(ProvidersSettings settings, IFrameworkPlugin[] plugins)
    {
        var registry = CreateRegistry(plugins);
        var secrets = BuildSecretProvider(registry, settings);
        var reporter = ResolveReporter(registry, settings.Reporting);
        lock (Gate)
        {
            _registry = registry;
            _settings = settings;
            _reporter = reporter;
            SettingsLoader.SecretProvider = secrets;
        }
        var selection =
            $"[Providers] {ProviderKinds.Logging}={settings.Logging}, {ProviderKinds.ResultsPublisher}={settings.EffectiveResultsPublisher}, " +
            $"{ProviderKinds.Secrets}={string.Join(" > ", settings.EffectiveSecrets)}, {ProviderKinds.Reporting}={settings.Reporting}, {ProviderKinds.Http}={settings.Http}, {ProviderKinds.Resilience}={settings.Resilience}, {ProviderKinds.Ui}={settings.Ui}, {ProviderKinds.MobileUi}={settings.MobileUi}";
        System.Console.WriteLine(selection);
        RunLog.Write("INFO", "framework", selection);
        return registry;
    }

    /// <summary>The built-in providers plus those of <paramref name="plugins"/>.</summary>
    public static ProviderRegistry CreateRegistry(IEnumerable<IFrameworkPlugin> plugins)
    {
        var registry = new ProviderRegistry();
        new BuiltInPlugin().Register(registry);
        foreach (var plugin in plugins)
        {
            plugin.Register(registry);
        }
        return registry;
    }

    /// <summary>The reporter called <paramref name="name"/>, or console (with one message) if it isn't registered.</summary>
    public static ITestReporter ResolveReporter(ProviderRegistry registry, string name)
    {
        if (registry.TryGet<ITestReporter>(name, out var reporter))
        {
            return reporter;
        }
        ProviderFallback.Report(name, "not registered", "console", ProviderKinds.Reporting);
        return registry.TryGet<ITestReporter>("console", out var console) ? console : new ConsoleTestReporter();
    }

    /// <summary>The selected secret providers, tried in order (environment first by default).</summary>
    /// <exception cref="InvalidOperationException">A selected provider isn't registered or can't be created.</exception>
    public static ISecretProvider BuildSecretProvider(ProviderRegistry registry, ProvidersSettings settings)
    {
        var providers = settings.EffectiveSecrets
            .Select(name => registry.Get<ISecretProvider>(ProviderKinds.Secrets, name))
            .ToArray();
        return providers.Length == 1 ? providers[0] : new CompositeSecretProvider(providers);
    }
}
