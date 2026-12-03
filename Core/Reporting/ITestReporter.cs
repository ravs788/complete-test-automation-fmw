namespace Core.Reporting;

/// <summary>
/// Test reporting contract (R39): what the framework and tests need from a report, independent of the reporting
/// library. Implementations must never fail a test: everything except a step's own body is best effort.
/// Selected with <c>"Reporting"</c> in <c>providers.json</c>; tests use the <see cref="Report"/> helper.
/// </summary>
public interface ITestReporter
{
    /// <summary>
    /// Called once per run when the first test starts (not when tests are only discovered), e.g. to clear the previous
    /// run's results (R75).
    /// </summary>
    void BeginRun();

    /// <summary>Renames the current test, e.g. <c>name => $"{name} (chrome)"</c>.</summary>
    void UpdateTestName(Func<string, string> update);

    /// <summary>Groups the current test (layer, app, feature) and tags it, from <see cref="ReportSuiteAttribute"/> / <see cref="ReportTagsAttribute"/>.</summary>
    void SetSuite(string parentSuite, string suite, string subSuite, IReadOnlyList<string> tags);

    /// <summary>Adds a name/value parameter to the current test.</summary>
    /// <param name="name">Parameter name.</param>
    /// <param name="value">Parameter value (redacted by the reporter).</param>
    /// <param name="excludeFromHistory">
    /// True for values that change on every run by design (timestamps, durations). Reporters that match a test across
    /// runs must not use such a parameter to identify it; otherwise every run looks like a new test (R71).
    /// </param>
    void AddParameter(string name, string value, bool excludeFromHistory = false);

    /// <summary>Attaches a file (screenshot, trace, …) to the current test.</summary>
    void Attach(string name, string contentType, byte[] content, string fileExtension);

    /// <summary>Runs <paramref name="body"/> as a named step; its exceptions propagate unchanged.</summary>
    void Step(string name, Action body);

    /// <summary>Runs <paramref name="body"/> as a named step; its exceptions propagate unchanged.</summary>
    Task StepAsync(string name, Func<Task> body);
}
