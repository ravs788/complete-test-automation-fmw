using System.Globalization;
using Core.Logging;

namespace Tests.Unit.Logging;

public class LogIndexNameTests
{
    private static readonly DateTime At = new(2026, 12, 8, 14, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Resolve_Should_UseTheGregorianDate_When_TheCultureUsesAnotherCalendar()
    {
        // Arrange: th-TH formats dates in the Thai Buddhist calendar (2026 is 2569).
        var original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("th-TH");
        string index;
        try
        {
            // Act
            index = LogIndexName.Resolve("api-logs-{0:yyyy.MM.dd}", At);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }

        // Assert: one index per day, named the same on every machine (R98).
        Assert.Equal("api-logs-2026.12.08", index);
    }

    [Theory]
    [InlineData("UI-Web-Logs-{0:yyyy.MM.dd}", "ui-web-logs-2026.12.08")]
    [InlineData("fixed-Index", "fixed-index")]
    [InlineData("broken-{0", "broken-{0")]
    public void Resolve_Should_LowercaseAndKeepInvalidPatterns(string pattern, string expected)
    {
        // Arrange: patterns with upper case, without a placeholder and with an invalid format item.
        // Act
        var index = LogIndexName.Resolve(pattern, At);

        // Assert: Elasticsearch needs lowercase names; an invalid pattern is used as it is.
        Assert.Equal(expected, index);
    }
}
