using System.Globalization;

namespace Core.Logging;

/// <summary>Turns a logger's index pattern, e.g. <c>api-logs-{0:yyyy.MM.dd}</c>, into the index name for a time.</summary>
public static class LogIndexName
{
    /// <summary>
    /// Formats <paramref name="pattern"/> with <paramref name="utc"/> in the invariant culture, so the date is Gregorian
    /// whatever the machine's culture (R98), and lowercases it as Elasticsearch requires. A pattern that isn't a valid
    /// format string is used as it is.
    /// </summary>
    public static string Resolve(string pattern, DateTime utc)
    {
        try
        {
            return string.Format(CultureInfo.InvariantCulture, pattern, utc).ToLowerInvariant();
        }
        catch (FormatException)
        {
            return pattern.ToLowerInvariant();
        }
    }
}
