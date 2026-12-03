using Allure.Net.Commons;
using Allure.Net.Commons.Functions;
using Core.Reporting.Allure;

namespace Tests.Unit.Reporting;

/// <summary>Allure-specific reporter behaviour, checked against a real Allure test result (no results file is written).</summary>
public class AllureTestReporterTests
{
    /// <summary>Runs <paramref name="act"/> inside a started Allure test case and returns that test's result.</summary>
    private static Task<TestResult> InAllureTestAsync(Action<AllureTestReporter> act) =>
        // A fresh, empty context: this unit test may already be running inside Allure.Xunit's own test context, and
        // the sample test must not touch it. RunInContext restores the previous context afterwards.
        Task.Run(() =>
        {
            var result = new TestResult { uuid = Guid.NewGuid().ToString(), name = "t", fullName = "Tests.Sample.T()" };
            AllureLifecycle.Instance.RunInContext(new AllureContext(), () =>
            {
                AllureLifecycle.Instance.StartTestCase(result);
                try
                {
                    act(new AllureTestReporter());
                }
                finally
                {
                    AllureLifecycle.Instance.StopTestCase();
                }
            });
            return result;
        });

    [Fact]
    public async Task AddParameter_Should_MarkOnlyRequestedParameters_AsExcludedFromHistory()
    {
        // Arrange & Act
        var result = await InAllureTestAsync(reporter =>
        {
            reporter.AddParameter("browser", "chromium");
            reporter.AddParameter("Start Time", "2026-12-03 10:00:00.000", excludeFromHistory: true);
        });

        // Assert: the timing value is shown but excluded; the browser still identifies the test.
        Assert.Collection(result.parameters,
            p => { Assert.Equal("browser", p.name); Assert.Equal("chromium", p.value); Assert.False(p.excluded); },
            p => { Assert.Equal("Start Time", p.name); Assert.Equal("2026-12-03 10:00:00.000", p.value); Assert.True(p.excluded); });
    }

    [Fact]
    public async Task HistoryId_Should_IgnoreExcludedTimingValues_ButNotIdentifyingParameters()
    {
        // Arrange: two runs of the same test with different timings, and one on another browser.
        static Task<TestResult> Run(string browser, string start) => InAllureTestAsync(reporter =>
        {
            reporter.AddParameter("browser", browser);
            reporter.AddParameter("Start Time", start, excludeFromHistory: true);
            reporter.AddParameter("Duration (s)", start[^3..], excludeFromHistory: true);
        });
        var first = await Run("chromium", "2026-12-03 10:00:00.111");
        var second = await Run("chromium", "2026-12-03 11:30:00.222");
        var otherBrowser = await Run("webkit", "2026-12-03 10:00:00.111");

        // Act
        string HistoryId(TestResult r) => IdFunctions.CreateHistoryId(r.fullName, r.parameters);

        // Assert: timing doesn't change the history ID; a different browser does.
        Assert.Equal(HistoryId(first), HistoryId(second));
        Assert.NotEqual(HistoryId(first), HistoryId(otherBrowser));
    }
}
