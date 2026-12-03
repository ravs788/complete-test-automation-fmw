using System.Text.Json;
using Core.Security;

namespace Core.Logging;

/// <summary>Shared diagnostic body formatting; sinks retain their own envelope and output destination.</summary>
internal static class LogText
{
    public static string Format(string message, LogMetadata? metadata, string metadataSeparator, bool indentContinuation = false)
    {
        var text = DiagnosticRedactor.Redact(message);
        if (indentContinuation)
        {
            text = text.TrimEnd().ReplaceLineEndings("\n    ");
        }
        if (metadata is not null)
        {
            try { text += metadataSeparator + JsonSerializer.Serialize(metadata.Redacted()); }
            catch (NotSupportedException) { /* Keep the message when metadata cannot be serialized. */ }
        }
        return text;
    }
}
