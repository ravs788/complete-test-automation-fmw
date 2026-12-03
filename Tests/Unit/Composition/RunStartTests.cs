using Core.Composition;
using Core.Reporting;

namespace Tests.Unit.Composition;

/// <summary>The reporter's run begins once, when the first test starts (R75).</summary>
public class RunStartTests
{
    private sealed class CountingReporter(Action? onBegin = null) : ITestReporter
    {
        private int _begins;
        public int Begins => Volatile.Read(ref _begins);

        public void BeginRun()
        {
            Interlocked.Increment(ref _begins);
            onBegin?.Invoke();
        }

        public void UpdateTestName(Func<string, string> update) { }
        public void SetSuite(string parentSuite, string suite, string subSuite, IReadOnlyList<string> tags) { }
        public void AddParameter(string name, string value, bool excludeFromHistory = false) { }
        public void Attach(string name, string contentType, byte[] content, string fileExtension) { }
        public void Step(string name, Action body) => body();
        public Task StepAsync(string name, Func<Task> body) => body();
    }

    private static void NoError(Exception ex) => Assert.Fail($"Unexpected error: {ex.Message}");

    [Fact]
    public void BeginOnce_Should_BeginTheRunOnlyOnce()
    {
        // Arrange
        var runStart = new RunStart();
        var reporter = new CountingReporter();

        // Act
        runStart.BeginOnce(() => reporter, NoError);
        runStart.BeginOnce(() => reporter, NoError);
        runStart.BeginOnce(() => reporter, NoError);

        // Assert
        Assert.Equal(1, reporter.Begins);
    }

    [Fact]
    public void BeginOnce_Should_NotResolveTheReporter_AfterTheFirstCall()
    {
        // Arrange
        var runStart = new RunStart();
        var resolved = 0;
        ITestReporter Resolve() { resolved++; return new CountingReporter(); }

        // Act
        runStart.BeginOnce(Resolve, NoError);
        runStart.BeginOnce(Resolve, NoError);

        // Assert
        Assert.Equal(1, resolved);
    }

    [Fact]
    public async Task BeginOnce_Should_MakeConcurrentCallers_WaitUntilTheRunHasBegun()
    {
        // Arrange: the first BeginRun blocks until released, while other "tests" start.
        var runStart = new RunStart();
        using var release = new ManualResetEventSlim();
        var beginning = new TaskCompletionSource();
        var reporter = new CountingReporter(() => { beginning.SetResult(); release.Wait(TimeSpan.FromSeconds(10)); });
        var first = Task.Run(() => runStart.BeginOnce(() => reporter, NoError));
        await beginning.Task;
        const int callers = 4;
        using var entered = new CountdownEvent(callers);

        // Act: each caller signals right before calling BeginOnce, so the check below can't run before they've tried.
        var others = Enumerable.Range(0, callers)
            .Select(_ => Task.Run(() => { entered.Signal(); runStart.BeginOnce(() => reporter, NoError); }))
            .ToArray();
        Assert.True(entered.Wait(TimeSpan.FromSeconds(10)), "callers didn't start");
        await Task.Delay(50);
        var finishedEarly = others.Count(t => t.IsCompleted);
        release.Set();
        await Task.WhenAll([first, .. others]);

        // Assert: nobody went ahead while the results were being cleared, and the run began once.
        Assert.Equal(0, finishedEarly);
        Assert.Equal(1, reporter.Begins);
    }

    [Fact]
    public void BeginOnce_Should_ReportTheError_And_NotThrow_When_BeginRunFails()
    {
        // Arrange
        var runStart = new RunStart();
        var reporter = new CountingReporter(() => throw new IOException("results folder locked"));
        var errors = new List<Exception>();

        // Act: reporting is best effort, so no test fails; the error is reported once and not retried.
        runStart.BeginOnce(() => reporter, errors.Add);
        runStart.BeginOnce(() => reporter, errors.Add);

        // Assert
        Assert.Equal("results folder locked", Assert.Single(errors).Message);
        Assert.Equal(1, reporter.Begins);
    }
}
