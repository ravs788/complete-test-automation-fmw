using Core.Reporting;

namespace Core.Composition;

/// <summary>
/// Begins the reporter's run (e.g. clears the previous run's results) once, when the first test starts (R75). Doing
/// it when the framework is configured would also run during test discovery (IDE test explorers, <c>--list-tests</c>),
/// which deletes the last run's results without writing new ones.
/// </summary>
internal sealed class RunStart
{
    private readonly object _gate = new();
    private bool _begun;

    /// <summary>
    /// Calls <see cref="ITestReporter.BeginRun"/> on the first call only. Concurrent callers wait until it has finished,
    /// so no test writes results that are then cleared. Reporting is best effort: if beginning the run fails (e.g. a
    /// locked results file), <paramref name="onError"/> is told and no test fails; it isn't retried.
    /// </summary>
    public void BeginOnce(Func<ITestReporter> reporter, Action<Exception> onError)
    {
        lock (_gate)
        {
            if (_begun)
            {
                return;
            }
            _begun = true;
            try
            {
                reporter().BeginRun();
            }
            catch (Exception ex)
            {
                onError(ex);
            }
        }
    }
}
