using System.Text;
using System.Text.Json;
using Core.Security;

namespace Core.Logging.Files;

/// <summary>
/// One plain-text log file (R66). Thread-safe: parallel tests write whole lines, never interleaved characters. Every
/// line is flushed straight away, so the file is complete even if the test host is killed. Messages are redacted
/// like every other diagnostic sink. Writing never throws: a log failure must not fail a test.
/// </summary>
public sealed class RunLogFile : IDisposable
{
    private static readonly JsonSerializerOptions MetadataJson = new() { WriteIndented = false };
    private const string ContinuationIndent = "\n    ";

    private readonly object _gate = new();
    private StreamWriter? _writer;

    /// <summary>Creates (or truncates) <paramref name="path"/>, creating its folder, and writes <paramref name="headerLines"/>.</summary>
    public RunLogFile(string path, IEnumerable<string>? headerLines = null)
    {
        Path = System.IO.Path.GetFullPath(path);
        Directory.CreateDirectory(System.IO.Path.GetDirectoryName(Path)!);
        var stream = new FileStream(Path, FileMode.Create, FileAccess.Write, FileShare.Read);
        _writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)) { AutoFlush = true, NewLine = "\n" };
        foreach (var line in headerLines ?? [])
        {
            _writer.WriteLine(DiagnosticRedactor.Redact(line));
        }
    }

    /// <summary>Full path of the log file.</summary>
    public string Path { get; }

    /// <summary>
    /// Appends <c>&lt;UTC time&gt; &lt;LEVEL&gt; [&lt;category&gt;] &lt;message&gt;</c>, plus the metadata as JSON when
    /// given. <paramref name="at"/> is the time to show (default: now), for lines that were held before the file opened.
    /// </summary>
    public void Write(string level, string category, string message, LogMetadata? metadata = null, DateTime? at = null)
    {
        var line = new StringBuilder()
            .Append((at ?? DateTime.UtcNow).ToString("yyyy-MM-ddTHH:mm:ss.fffZ"))
            .Append(' ').Append(level.PadRight(5))
            .Append(" [").Append(category).Append("] ")
            // Multi-line messages (call logs, stack traces) continue indented, so every entry starts with its time.
            .Append(DiagnosticRedactor.Redact(message).TrimEnd().ReplaceLineEndings(ContinuationIndent));
        if (metadata is not null)
        {
            try
            {
                line.Append(" | ").Append(JsonSerializer.Serialize(metadata.Redacted(), MetadataJson));
            }
            catch (NotSupportedException)
            {
                // Metadata that can't be serialized is left out; the message is still logged.
            }
        }

        lock (_gate)
        {
            try
            {
                _writer?.WriteLine(line.ToString());
            }
            catch (IOException)
            {
                // Disk full or file removed: keep the test running.
            }
            catch (ObjectDisposedException)
            {
                // Closed at process exit while a late line was being written.
            }
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            _writer?.Dispose();
            _writer = null;
        }
    }
}
