using System.Text;
using Core.Api;
using Core.Http;
using Core.Resilience;
using Domain.Api.RestfulBooker;

namespace Tests.Unit.Api;

/// <summary>Deleting a test's booking afterwards (R74): expected outcomes, token refresh and unexpected statuses.</summary>
public class BookingCleanupTests
{
    private sealed class ScriptedTransport(params int[] statuses) : IHttpTransport, IHttpTransportFactory
    {
        public List<HttpRequestData> Requests { get; } = [];

        public Task<HttpResponseData> SendAsync(HttpRequestData request, CancellationToken cancellationToken = default)
        {
            Requests.Add(request);
            var status = statuses[Math.Min(Requests.Count, statuses.Length) - 1];
            return Task.FromResult(new HttpResponseData(status, "", new Dictionary<string, string>(), Encoding.UTF8.GetBytes("")));
        }

        public Task<IHttpTransport> CreateAsync(string baseUrl, IReadOnlyDictionary<string, string> defaultHeaders) =>
            Task.FromResult<IHttpTransport>(this);

        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }

    private sealed class Run
    {
        public List<string> Info { get; } = [];
        public List<string> Errors { get; } = [];
        public List<bool> TokenRequests { get; } = [];
        public ScriptedTransport Transport { get; }

        public Run(params int[] statuses) => Transport = new ScriptedTransport(statuses);

        public async Task<int> DeleteAsync(int id = 7)
        {
            await using var client = await ApiClient.CreateAsync("http://unused/", new RetryOptions { MaxRetries = 0 }, transports: Transport);
            return await BookingCleanup.DeleteAsync(
                client,
                id,
                fresh =>
                {
                    TokenRequests.Add(fresh);
                    return Task.FromResult<IReadOnlyDictionary<string, string>>(
                        new Dictionary<string, string> { ["Cookie"] = fresh ? "token=new" : "token=cached" });
                },
                Info.Add,
                Errors.Add);
        }
    }

    [Theory]
    [InlineData(201)]
    [InlineData(404)]
    [InlineData(405)]
    public async Task Delete_Should_LogInfoOnly_When_StatusIsExpected(int status)
    {
        // Arrange
        var run = new Run(status);

        // Act
        var result = await run.DeleteAsync();

        // Assert: one DELETE with the cached token, logged as information.
        Assert.Equal(status, result);
        Assert.Equal([$"[Cleanup] DELETE booking/7 -> {status}"], run.Info);
        Assert.Empty(run.Errors);
        Assert.Equal([false], run.TokenRequests);
        Assert.Equal("DELETE", Assert.Single(run.Transport.Requests).Method);
    }

    [Theory]
    [InlineData(401)]
    [InlineData(403)]
    public async Task Delete_Should_RetryOnceWithFreshToken_When_TokenIsRejected(int rejected)
    {
        // Arrange
        var run = new Run(rejected, 201);

        // Act
        var result = await run.DeleteAsync();

        // Assert: the second DELETE used a fresh token and succeeded.
        Assert.Equal(201, result);
        Assert.Equal([false, true], run.TokenRequests);
        Assert.Equal(["token=cached", "token=new"], run.Transport.Requests.Select(r => r.Headers["Cookie"]));
        Assert.Equal([$"[Cleanup] DELETE booking/7 -> {rejected}; retrying with a fresh token", "[Cleanup] DELETE booking/7 -> 201"], run.Info);
        Assert.Empty(run.Errors);
    }

    [Fact]
    public async Task Delete_Should_ReportError_When_FreshTokenIsAlsoRejected()
    {
        // Arrange
        var run = new Run(403, 403);

        // Act
        var result = await run.DeleteAsync();

        // Assert: only one retry, then an error saying the booking may remain.
        Assert.Equal(403, result);
        Assert.Equal(2, run.Transport.Requests.Count);
        Assert.Equal(["[Cleanup] DELETE booking/7 -> 403: unexpected status, the booking may still exist"], run.Errors);
    }

    [Fact]
    public async Task Delete_Should_ReportError_When_StatusIsUnexpected()
    {
        // Arrange: a server error that the client doesn't retry (MaxRetries = 0).
        var run = new Run(500);

        // Act
        await run.DeleteAsync();

        // Assert: no token refresh for a non-auth failure; reported as an error.
        Assert.Equal([false], run.TokenRequests);
        Assert.Empty(run.Info);
        Assert.Equal(["[Cleanup] DELETE booking/7 -> 500: unexpected status, the booking may still exist"], run.Errors);
    }
}
