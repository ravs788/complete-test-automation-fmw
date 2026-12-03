using Tests.Infrastructure;

namespace Tests.Unit.Api;

/// <summary>Auth headers shared by a test's cleanups (R74, R76).</summary>
public class CleanupAuthTests
{
    private sealed class Requests
    {
        public int Count { get; private set; }
        public Queue<Func<Task<IReadOnlyDictionary<string, string>>>> Results { get; } = new();

        public Task<IReadOnlyDictionary<string, string>> Next()
        {
            Count++;
            return Results.Count > 0 ? Results.Dequeue()() : Ok($"token=t{Count}");
        }

        public static Task<IReadOnlyDictionary<string, string>> Ok(string cookie) =>
            Task.FromResult<IReadOnlyDictionary<string, string>>(new Dictionary<string, string> { ["Cookie"] = cookie });
    }

    [Fact]
    public async Task GetAsync_Should_ReuseOneToken_ForAllCleanups()
    {
        // Arrange
        var requests = new Requests();
        var auth = new CleanupAuth(requests.Next);

        // Act
        var first = await auth.GetAsync(fresh: false);
        var second = await auth.GetAsync(fresh: false);

        // Assert
        Assert.Same(first, second);
        Assert.Equal(1, requests.Count);
    }

    [Fact]
    public async Task GetAsync_Should_RequestANewToken_When_FreshIsRequested()
    {
        // Arrange
        var requests = new Requests();
        var auth = new CleanupAuth(requests.Next);
        await auth.GetAsync(fresh: false);

        // Act
        var renewed = await auth.GetAsync(fresh: true);
        var afterwards = await auth.GetAsync(fresh: false);

        // Assert: the new token replaces the old one for later cleanups.
        Assert.Equal("token=t2", renewed["Cookie"]);
        Assert.Same(renewed, afterwards);
        Assert.Equal(2, requests.Count);
    }

    [Fact]
    public async Task GetAsync_Should_NotReuseAFailedRequest()
    {
        // Arrange: the first token request times out.
        var requests = new Requests();
        requests.Results.Enqueue(() => Task.FromException<IReadOnlyDictionary<string, string>>(new TimeoutException("auth timed out")));
        var auth = new CleanupAuth(requests.Next);

        // Act
        await Assert.ThrowsAsync<TimeoutException>(() => auth.GetAsync(fresh: false));
        var retried = await auth.GetAsync(fresh: false);

        // Assert: the next cleanup asked again instead of rethrowing the cached failure.
        Assert.Equal("token=t2", retried["Cookie"]);
        Assert.Equal(2, requests.Count);
    }
}
