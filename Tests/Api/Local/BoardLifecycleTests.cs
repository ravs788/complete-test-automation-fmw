using Core.Api;
using Core.Reporting;
using Tests.Fixtures.Local;
using Tests.Infrastructure;
using TestTargets.TaskBoard;
using TestTargets.TaskBoard.Contracts;

namespace Tests.Api.Local;

[ReportSuite("API", "Local task board", "Isolation")]
[ReportTags("local", "api", "isolation")]
[Trait("Category", "local")]
public class BoardLifecycleTests : LocalTestBase
{
    [Fact]
    public Task Target_Should_ReferenceNoFrameworkOrTestAssemblies() => RunAsync(() =>
    {
        // Arrange & Act
        var references = typeof(BoardHost).Assembly.GetReferencedAssemblies().Select(assembly => assembly.Name!);

        // Assert
        Assert.DoesNotContain(references, name => name == "Core" || name.StartsWith("Core.", StringComparison.Ordinal)
            || name.StartsWith("Tests", StringComparison.Ordinal) || name.StartsWith("xunit", StringComparison.OrdinalIgnoreCase));
        return Task.CompletedTask;
    });

    [Fact]
    public Task Hosts_Should_IsolateState_And_ReleaseOwnedEndpoint() => RunAsync(async () =>
    {
        // Arrange: two live hosts model concurrent tests, with separate data and OS-assigned ports.
        await using var other = await BoardHost.StartAsync();
        await using var firstClient = await CreateClientAsync("httpclient");
        await using var secondClient = await ApiClient.CreateAsync(other.BaseUrl, transports: LocalProviders.Http("httpclient"));

        // Act
        var created = await firstClient.PostAsync<BoardItem>("api/items", new CreateItem("only on first"));

        // Assert
        Assert.Equal("127.0.0.1", new Uri(Target.BaseUrl).Host);
        Assert.Equal("127.0.0.1", new Uri(other.BaseUrl).Host);
        Assert.NotEqual(Target.BaseUrl, other.BaseUrl);
        Assert.Equal(created, Assert.Single((await firstClient.GetAsync<BoardItem[]>("api/items"))!));
        Assert.Empty((await secondClient.GetAsync<BoardItem[]>("api/items"))!);

        // Act & Assert: server disposal releases the listener; no test process owns this port afterward.
        var address = other.BaseUrl;
        await other.DisposeAsync();
        using var probe = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
        await Assert.ThrowsAsync<HttpRequestException>(() => probe.GetAsync(address));
    });
}
