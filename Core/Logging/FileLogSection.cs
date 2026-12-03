namespace Core.Logging;

/// <summary>
/// The run log file (R66): a plain-text copy of every log line of a test run, written next to whichever logging
/// provider is selected. Override with <c>LOGGING_File__Enabled</c> / <c>LOGGING_File__Directory</c>.
/// </summary>
public sealed record FileLogSection
{
    /// <summary>Write the run log file. On by default; set to false to log only to the selected provider.</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>
    /// Folder for the log files. A relative path is resolved against the repository root (the folder holding
    /// <c>logging-config.json</c>). Default: <c>TestResults/logs</c> (ignored by Git).
    /// </summary>
    public string Directory { get; init; } = "TestResults/logs";

    /// <summary>
    /// How many run logs to keep per test project, including the new one; older ones are deleted when a run starts.
    /// 0 or less keeps all.
    /// </summary>
    public int KeepLast { get; init; } = 20;
}
