using System.Globalization;
using Core.Logging;
using Core.Testing;

namespace Tests.Unit.Testing;

public class TestRunnerTests
{
    private sealed class RecordingLogger : ILoggingService
    {
        public List<string> Lines { get; } = [];
        public void Configure(string indexFormat, string? username = null, string? password = null, string? elasticUrl = null) { }
        public void Info(string message, LogMetadata? metadata = null) => Lines.Add("INFO " + message);
        public void Error(string message, LogMetadata? metadata = null) => Lines.Add("ERROR " + message);
        public void Debug(string message, LogMetadata? metadata = null) => Lines.Add("DEBUG " + message);
        public void Shutdown() { }
    }

    private static TestRunInfo Info(ILoggingService logger) => new(logger, "unit", typeof(TestRunnerTests), "Sample");

    [Fact]
    public async Task RunAsync_Should_RunCleanup_And_NotCallOnFailure_When_BodyPasses()
    {
        // Arrange
        var logger = new RecordingLogger();
        var failed = false;
        var cleaned = false;

        // Act
        await TestRunner.RunAsync(Info(logger), () => Task.CompletedTask,
            onFailureAsync: () => { failed = true; return Task.CompletedTask; },
            cleanupAsync: () => { cleaned = true; return Task.CompletedTask; });

        // Assert
        Assert.False(failed);
        Assert.True(cleaned);
        Assert.Contains(logger.Lines, l => l.StartsWith("INFO [Finish]") && l.Contains("Outcome: Passed"));
    }

    [Fact]
    public async Task RunAsync_Should_CallOnFailure_RunCleanup_And_Rethrow_When_BodyThrows()
    {
        // Arrange
        var logger = new RecordingLogger();
        var failed = false;
        var cleaned = false;

        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => TestRunner.RunAsync(Info(logger),
            () => throw new InvalidOperationException("boom"),
            onFailureAsync: () => { failed = true; return Task.CompletedTask; },
            cleanupAsync: () => { cleaned = true; return Task.CompletedTask; }));

        // Assert: failure details and lifecycle callbacks are preserved.
        Assert.Equal("boom", ex.Message);
        Assert.True(failed);
        Assert.True(cleaned);
        Assert.Contains(logger.Lines, l => l.StartsWith("ERROR [Failed]") && l.Contains("boom"));
    }

    [Fact]
    public async Task RunAsync_Should_KeepTheOriginalError_When_OnFailureThrows()
    {
        // Arrange: supply a failing body and a failure handler that also throws.
        // Act & Assert
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => TestRunner.RunAsync(Info(new RecordingLogger()),
            () => throw new InvalidOperationException("original"),
            onFailureAsync: () => throw new IOException("screenshot failed")));

        // Assert: the body failure remains the reported error.
        Assert.Equal("original", ex.Message);
    }

    [Fact]
    public async Task RunAsync_Should_LogRedactedHookError_When_OnFailureThrows()
    {
        // Arrange: a failing body and a failure handler whose error carries a secret.
        var logger = new RecordingLogger();

        // Act
        await Assert.ThrowsAsync<InvalidOperationException>(() => TestRunner.RunAsync(Info(logger),
            () => throw new InvalidOperationException("original"),
            onFailureAsync: () => throw new IOException("screenshot failed: Authorization: Bearer canary-hook")));

        // Assert: one error line explains the missing diagnostics, without the secret (R91).
        var line = Assert.Single(logger.Lines, l => l.StartsWith("ERROR [Failure hook]"));
        Assert.Contains("screenshot failed", line);
        Assert.DoesNotContain("canary", line, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task RunAsync_Should_KeepTheOriginalError_When_HookAndItsLogLineBothThrow()
    {
        // Arrange: the failure hook throws, and so does logging the hook's error.
        var logger = new HookLogThrowingLogger();

        // Act
        var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => TestRunner.RunAsync(Info(logger),
            () => throw new InvalidOperationException("original"),
            onFailureAsync: () => throw new IOException("screenshot failed")));

        // Assert: the body failure still decides the outcome (R91).
        Assert.Equal("original", ex.Message);
    }

    [Fact]
    public async Task RunAsync_Should_FormatDurationWithAPoint_When_CultureUsesADecimalComma()
    {
        // Arrange: a culture whose decimal separator is a comma (the duration string is also what's published).
        var logger = new RecordingLogger();
        var original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
        try
        {
            // Act
            await TestRunner.RunAsync(Info(logger), () => Task.CompletedTask, onFailureAsync: () => Task.CompletedTask);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }

        // Assert: the duration is "seconds.milliseconds" (R96).
        var finish = Assert.Single(logger.Lines, l => l.StartsWith("INFO [Finish]"));
        Assert.Matches(@"Duration\(s\): \d+\.\d{3}$", finish);
    }

    [Fact]
    public void CreateResult_Should_PublishUtcTimes_When_GivenLocalTimes()
    {
        // Arrange: local times, as a caller on a machine outside UTC might pass.
        var start = new DateTime(2026, 12, 8, 19, 30, 0, DateTimeKind.Local);
        var end = start.AddSeconds(2);

        // Act
        var result = TestRunner.CreateResult(Info(new RecordingLogger()), "Passed", "", start, end, "2.000", _ => null);

        // Assert: every published time is UTC (R92).
        Assert.Equal(DateTimeKind.Utc, result.StartTime!.Value.Kind);
        Assert.Equal(start.ToUniversalTime(), result.StartTime);
        Assert.Equal(end.ToUniversalTime(), result.EndTime);
        Assert.EndsWith("Z", result.RunTime);
    }

    [Theory]
    [InlineData("nightly", "True", "PullRequest", "nightly")]
    [InlineData(null, "True", "PullRequest", "ci:PullRequest")]
    [InlineData(null, "True", null, "ci")]
    [InlineData("  ", null, null, "local")]
    [InlineData(null, null, "Manual", "local")]
    public void ResolveTriggeredBy_Should_PreferConfiguredThenCiReasonThenLocal(string? configured, string? tfBuild, string? reason, string expected)
    {
        // Arrange: a pipeline also sets the requester's name, which must never be published.
        var environment = new Dictionary<string, string?>
        {
            ["RESULTS_TRIGGERED_BY"] = configured,
            ["TF_BUILD"] = tfBuild,
            ["BUILD_REASON"] = reason,
            ["BUILD_REQUESTEDFOR"] = "Jane Doe",
        };

        // Act
        var triggeredBy = TestRunner.ResolveTriggeredBy(name => environment.GetValueOrDefault(name));

        // Assert: no person's name, neither the OS account nor the pipeline requester (R92).
        Assert.Equal(expected, triggeredBy);
    }

    /// <summary>Ignores every line except the failure-hook error line, on which it throws.</summary>
    private sealed class HookLogThrowingLogger : ILoggingService
    {
        public void Configure(string indexFormat, string? username = null, string? password = null, string? elasticUrl = null) { }
        public void Info(string message, LogMetadata? metadata = null) { }
        public void Error(string message, LogMetadata? metadata = null)
        {
            if (message.StartsWith("[Failure hook]", StringComparison.Ordinal)) throw new InvalidOperationException("logger down");
        }
        public void Debug(string message, LogMetadata? metadata = null) { }
        public void Shutdown() { }
    }
}
