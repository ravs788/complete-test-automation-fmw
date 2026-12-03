using System.Runtime.InteropServices;
using Core.Security;

namespace Core.Logging.Files;

/// <summary>
/// The run log file of this test process (R66), opened from the <c>File</c> section of <c>logging-config.json</c>
/// when the first logger is created, and closed when the process exits. One file per test project per run that logs:
/// <c>&lt;Directory&gt;/&lt;test project&gt;-&lt;yyyyMMdd-HHmmss&gt;-&lt;process id&gt;.log</c>.
/// </summary>
/// <remarks>
/// Framework lines written before that (the provider selection from the module initializer, provider fallbacks) are
/// held and written first, with their original times. A process that creates no logger (the IDE discovering tests,
/// or a project whose tests don't log) creates no file.
/// </remarks>
public static class RunLog
{
    private static readonly RunLogSession Session = new(Open);

    /// <summary>Opens the run log on first use; null when it's turned off or couldn't be created.</summary>
    public static RunLogFile? Current => Session.Current;

    /// <summary>Writes a framework line (e.g. provider selection or fallback) to the run log, or holds it until it opens.</summary>
    public static void Write(string level, string category, string message) => Session.Write(level, category, message);

    /// <summary>
    /// Creates the run log file for <paramref name="project"/> as configured by <paramref name="settings"/>, first deleting
    /// that project's oldest logs so that at most <see cref="FileLogSection.KeepLast"/> remain. Null when turned off.
    /// </summary>
    /// <param name="settings">The <c>File</c> section of <c>logging-config.json</c>.</param>
    /// <param name="rootDirectory">Base for a relative <see cref="FileLogSection.Directory"/> (the repository root).</param>
    /// <param name="project">Test project name, the start of the file name.</param>
    /// <param name="startedUtc">Run start, in the file name and header.</param>
    /// <param name="processId">Test process id, in the file name, so parallel processes never share a file.</param>
    public static RunLogFile? Create(FileLogSection settings, string rootDirectory, string project, DateTime startedUtc, int processId)
        => Create(settings, rootDirectory, project, startedUtc, processId, DeleteOldLogs);

    internal static RunLogFile? Create(FileLogSection settings, string rootDirectory, string project, DateTime startedUtc, int processId,
        Action<string, string, int> prune)
    {
        if (!settings.Enabled)
        {
            return null;
        }

        var directory = Path.IsPathRooted(settings.Directory) ? settings.Directory : Path.Combine(rootDirectory, settings.Directory);
        try
        {
            prune(directory, project, settings.KeepLast - 1);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Console.Error.WriteLine(DiagnosticRedactor.Redact($"[RunLog] Could not prune old logs: {ex.Message}"));
        }
        return new RunLogFile(
            Path.Combine(directory, $"{project}-{startedUtc:yyyyMMdd-HHmmss}-{processId}.log"),
            [
                $"# Test run log: {project}",
                $"# Started (UTC): {startedUtc:yyyy-MM-dd HH:mm:ss}",
                $"# Process: {processId} · {RuntimeInformation.FrameworkDescription} · {RuntimeInformation.OSDescription}",
                "#",
            ]);
    }

    /// <summary>Deletes all but the newest <paramref name="keep"/> logs of <paramref name="project"/>; nothing when KeepLast is 0 or less.</summary>
    private static void DeleteOldLogs(string directory, string project, int keep)
    {
        if (keep < 0 || !Directory.Exists(directory))
        {
            return;
        }

        var old = new DirectoryInfo(directory).GetFiles($"{project}-*.log")
            .Where(f => IsLogOf(f.Name, project))
            .OrderByDescending(f => f.LastWriteTimeUtc)
            .Skip(keep);
        foreach (var file in old)
        {
            try
            {
                file.Delete();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                // Open or undeletable old file: leave it for a later run without blocking the new log.
            }
        }
    }

    /// <summary>
    /// True for <c>&lt;project&gt;-&lt;yyyyMMdd&gt;-&lt;HHmmss&gt;-&lt;pid&gt;.log</c> only, so <c>Tests</c> doesn't match
    /// <c>Tests-Unit-…</c>-style names of another project.
    /// </summary>
    private static bool IsLogOf(string fileName, string project)
    {
        var rest = fileName[(project.Length + 1)..^".log".Length].Split('-');
        return rest.Length == 3 && rest.All(part => part.Length > 0 && part.All(char.IsAsciiDigit));
    }

    private static RunLogFile? Open()
    {
        try
        {
            var file = Create(
                LoggingConfigProvider.Current.File, LoggingConfigProvider.FindRootPath(), TestProjectName(), DateTime.UtcNow, Environment.ProcessId);
            if (file is not null)
            {
                AppDomain.CurrentDomain.ProcessExit += (_, _) => file.Dispose();
                System.Console.WriteLine($"[RunLog] Writing this run's log to {file.Path}");
            }
            return file;
        }
        catch (Exception ex)
        {
            // Logging must never stop a test run: say why there's no file and carry on with the selected provider.
            System.Console.Error.WriteLine(DiagnosticRedactor.Redact($"[RunLog] Not writing a log file: {ex.Message}"));
            return null;
        }
    }

    /// <summary>
    /// The test project's name (e.g. <c>Tests.Unit</c>): the <c>.csproj</c> above the output folder
    /// (<c>&lt;project&gt;/bin/&lt;configuration&gt;/&lt;framework&gt;</c>). The output folder also holds the
    /// <c>.deps.json</c> of referenced test projects, so it can't tell which one is running. With a custom output
    /// folder the name falls back to <c>test-run</c> (the process id still keeps files apart).
    /// </summary>
    private static string TestProjectName()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        for (var level = 0; dir is not null && level < 4; level++, dir = dir.Parent)
        {
            var projects = dir.GetFiles("*.csproj");
            if (projects.Length == 1)
            {
                return Path.GetFileNameWithoutExtension(projects[0].Name);
            }
        }
        return "test-run";
    }
}
