using System.Runtime.CompilerServices;
using Core.Api;
using Core.Composition;
using Core.Logging;
using Core.Testing;
using Tests.Fixtures.Local;
using TestTargets.TaskBoard;

namespace Tests.Infrastructure;

/// <summary>Every test owns its server and data; clients and browser sessions are scoped inside each scenario.</summary>
public abstract class LocalTestBase : IAsyncLifetime
{
    private readonly ILoggingService _logger;

    protected LocalTestBase()
    {
        Framework.BeginRunOnce();
        _logger = LoggingServiceFactory.CreateLogger("local-logs-{0:yyyy.MM.dd}");
    }

    protected BoardHost Target { get; private set; } = null!;

    public Task InitializeAsync() => Framework.Reporter.StepAsync("Setup: start local target", async () =>
    {
        Target = await BoardHost.StartAsync();
    });

    public async Task DisposeAsync()
    {
        if (Target is not null)
            await Framework.Reporter.StepAsync("Teardown: stop local target", async () => await Target.DisposeAsync());
    }

    protected Task<ApiClient> CreateClientAsync(string provider) =>
        ApiClient.CreateAsync(Target.BaseUrl, transports: LocalProviders.Http(provider));

    protected Task RunAsync(Func<Task> body, [CallerMemberName] string name = "") =>
        TestRunner.RunAsync(new TestRunInfo(_logger, "local", GetType(), name), body);
}
