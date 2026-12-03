namespace Core.Logging.Files;

/// <summary>
/// Decorator (R66): writes every line to the run log file, then passes it on unchanged to the selected logger
/// (console, Elastic, …). Added by <see cref="LoggingServiceFactory"/>, so loggers and tests don't change.
/// </summary>
public sealed class FileLoggingService(ILoggingService inner, RunLogFile file, string category) : ILoggingService
{
    /// <summary>The logger this one passes every line on to.</summary>
    public ILoggingService Inner => inner;

    public void Configure(string indexFormat, string? username = null, string? password = null, string? elasticUrl = null) =>
        inner.Configure(indexFormat, username, password, elasticUrl);

    public void Info(string message, LogMetadata? metadata = null)
    {
        file.Write("INFO", category, message, metadata);
        inner.Info(message, metadata);
    }

    public void Error(string message, LogMetadata? metadata = null)
    {
        file.Write("ERROR", category, message, metadata);
        inner.Error(message, metadata);
    }

    public void Debug(string message, LogMetadata? metadata = null)
    {
        file.Write("DEBUG", category, message, metadata);
        inner.Debug(message, metadata);
    }

    /// <summary>Shuts down the inner logger only: the file is shared by every logger and closed when the process exits.</summary>
    public void Shutdown() => inner.Shutdown();

    /// <summary>
    /// A short name for the log lines, from a logger's index format: <c>ui-web-logs-{0:yyyy.MM.dd}</c> becomes
    /// <c>ui-web</c>.
    /// </summary>
    public static string CategoryFor(string indexFormat)
    {
        var name = indexFormat.Split('{')[0].Trim('-', '.', '_', ' ');
        if (name.EndsWith("-logs", StringComparison.OrdinalIgnoreCase))
        {
            name = name[..^"-logs".Length];
        }
        return name.Length > 0 ? name : "log";
    }
}
