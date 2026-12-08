using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Core.Composition;
using Core.Logging.Elastic;
using Core.Mobile.Ui;
using Core.Reporting.Allure;
using Core.Resilience.Polly;
using Core.Security.AzureKeyVault;

// The suite targets one configured device and browser profile.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Tests.UI.Mobile.Infrastructure;

/// <summary>Runs once when the test assembly is loaded, before any test.</summary>
internal static class TestRunSetup
{
    [ModuleInitializer]
    [SuppressMessage("Usage", "CA2255:The 'ModuleInitializer' attribute should not be used in libraries",
        Justification = "A test assembly is the entry point of its own test run; this is the one place that runs before every test.")]
    internal static void Initialize()
    {
        // Composition root (R40): the adapters this test project references. Which one is used for each contract is
        // chosen by name in providers.json (e.g. "Logging": "elastic", "Reporting": "allure"). This runs when the assembly loads, also
        // during test discovery, so nothing here clears results: the reporter begins the run (clearing the previous run's
        // results, R23) when the first test starts (Framework.BeginRunOnce, R75).
        Framework.Configure(new ElasticLoggingPlugin(), new AllureReportingPlugin(), new PollyResiliencePlugin(), new AppiumUiPlugin(), new AzureKeyVaultPlugin());
    }
}
