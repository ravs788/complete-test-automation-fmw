using System.Globalization;
using Core.Logging;
using Core.Logging.Files;
using Core.Security;

namespace Tests.Unit.Logging;

public sealed class RunLogFileTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"runlog-tests-{Guid.NewGuid():N}");

    private sealed class RecordingLogger : ILoggingService
    {
        public List<string> Lines { get; } = [];
        public bool ShutDown { get; private set; }
        public void Configure(string indexFormat, string? username = null, string? password = null, string? elasticUrl = null) { }
        public void Info(string message, LogMetadata? metadata = null) => Lines.Add("INFO " + message);
        public void Error(string message, LogMetadata? metadata = null) => Lines.Add("ERROR " + message);
        public void Debug(string message, LogMetadata? metadata = null) => Lines.Add("DEBUG " + message);
        public void Shutdown() => ShutDown = true;
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private static string Close(RunLogFile file)
    {
        file.Dispose();
        return file.Path;
    }

    private string[] ReadLines(RunLogFile file)
    {
        file.Dispose();
        return File.ReadAllLines(file.Path);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Create_Should_KeepLogging_WhenRetentionFails(bool denied)
    {
        // Arrange
        var settings = new FileLogSection { Directory = _directory };

        // Act
        using var file = RunLog.Create(settings, _directory, "Tests", DateTime.UtcNow, 42,
            (_, _, _) => throw (denied ? new UnauthorizedAccessException("retention denied") : new IOException("retention failed")));
        Assert.NotNull(file);
        file.Write("INFO", "api", "new run remains observable");

        // Assert
        Assert.Contains("new run remains observable", File.ReadAllText(file.Path));
    }

    [Fact]
    public void RunLogFile_Should_CreateFolder_And_WriteHeaderThenLevelCategoryAndMessage()
    {
        // Arrange
        var file = new RunLogFile(Path.Combine(_directory, "nested", "run.log"), ["# Test run log: sample"]);

        // Act
        file.Write("INFO", "ui-web", "[Start] LoginTests.Login_Should_Work");
        file.Write("ERROR", "api", "[Failed] BookingTests.Get: boom");
        var lines = ReadLines(file);

        // Assert
        Assert.Equal("# Test run log: sample", lines[0]);
        Assert.Matches(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}\.\d{3}Z INFO  \[ui-web\] \[Start\] LoginTests\.Login_Should_Work$", lines[1]);
        Assert.EndsWith("ERROR [api] [Failed] BookingTests.Get: boom", lines[2]);
    }

    [Fact]
    public void RunLogFile_Should_UseTheGivenTime_When_ALineWasHeldBeforeTheFileOpened()
    {
        // Arrange
        var file = new RunLogFile(Path.Combine(_directory, "run.log"));
        var heldAt = new DateTime(2026, 12, 3, 6, 44, 2, 717, DateTimeKind.Utc);

        // Act
        file.Write("INFO", "framework", "[Providers] Logging=console", at: heldAt);
        var lines = ReadLines(file);

        // Assert
        Assert.Equal("2026-12-03T06:44:02.717Z INFO  [framework] [Providers] Logging=console", lines.Single());
    }

    [Fact]
    public void RunLogFile_Should_WriteGregorianUtcTimes_When_TheCultureUsesAnotherCalendar()
    {
        // Arrange: th-TH formats dates in the Thai Buddhist calendar (2026 is 2569).
        var file = new RunLogFile(Path.Combine(_directory, "run.log"));
        var at = new DateTime(2026, 12, 3, 6, 44, 2, 717, DateTimeKind.Utc);
        var original = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("th-TH");
        try
        {
            // Act
            file.Write("INFO", "framework", "message", at: at);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }

        // Assert: the timestamp is the same whatever the culture (R96).
        Assert.StartsWith("2026-12-03T06:44:02.717Z ", ReadLines(file).Single());
    }

    [Fact]
    public void RunLogFile_Should_IndentContinuationLines_When_TheMessageHasSeveralLines()
    {
        // Arrange
        var file = new RunLogFile(Path.Combine(_directory, "run.log"));

        // Act
        file.Write("ERROR", "ui-web", "Could not fill the field.\r\nCall log:\n  - waiting for the field\n");
        var lines = ReadLines(file);

        // Assert
        Assert.Equal(3, lines.Length);
        Assert.EndsWith("ERROR [ui-web] Could not fill the field.", lines[0]);
        Assert.Equal("    Call log:", lines[1]);
        Assert.Equal("      - waiting for the field", lines[2]);
    }

    [Theory]
    [InlineData("\u2028")] // line separator
    [InlineData("\u2029")] // paragraph separator
    [InlineData("\u0085")] // next line
    [InlineData("\r")]
    public void RunLogFile_Should_NotLetAMessageStartAForgedEntry_When_ItContainsALineBreak(string lineBreak)
    {
        // Arrange: log injection (OWASP): a message tries to start a line that looks like its own entry.
        var file = new RunLogFile(Path.Combine(_directory, "run.log"));

        // Act
        file.Write("INFO", "api", $"user input{lineBreak}2026-12-03T00:00:00.000Z ERROR [api] forged");
        var text = File.ReadAllText(Close(file));

        // Assert: one entry; the rest is an indented continuation on its own line.
        Assert.DoesNotContain(lineBreak, text.Replace("\n", ""));
        Assert.Contains("\n    2026-12-03T00:00:00.000Z ERROR [api] forged", text);
    }

    [Fact]
    public void RunLogFile_Should_RedactRegisteredSecrets()
    {
        // Arrange
        var secret = $"run-log-secret-{Guid.NewGuid():N}";
        DiagnosticRedactor.RegisterSecret(secret);
        var file = new RunLogFile(Path.Combine(_directory, "run.log"));

        // Act
        file.Write("INFO", "api", $"token={secret}");
        var text = string.Join('\n', ReadLines(file));

        // Assert
        Assert.DoesNotContain(secret, text);
    }

    [Fact]
    public void RunLogFile_Should_KeepWholeLines_When_WrittenInParallel()
    {
        // Arrange
        var file = new RunLogFile(Path.Combine(_directory, "run.log"));

        // Act
        Parallel.For(0, 500, i => file.Write("INFO", "parallel", $"line {i:D3} end"));
        var lines = ReadLines(file);

        // Assert
        Assert.Equal(500, lines.Length);
        Assert.All(lines, line => Assert.Matches(@"INFO  \[parallel\] line \d{3} end$", line));
    }

    [Fact]
    public void RunLogFile_Should_AppendRedactedMetadataAsJson()
    {
        // Arrange
        var secret = $"metadata-secret-{Guid.NewGuid():N}";
        DiagnosticRedactor.RegisterSecret(secret);
        var file = new RunLogFile(Path.Combine(_directory, "run.log"));
        var metadata = new LogMetadata { TestMethodName = "Login_Should_Work", Status = "Failed", Reason = $"token {secret} rejected" };

        // Act
        file.Write("ERROR", "ui-web", "[Failed] Login_Should_Work", metadata);
        var line = Assert.Single(ReadLines(file));

        // Assert
        Assert.Contains("ERROR [ui-web] [Failed] Login_Should_Work | {", line);
        Assert.Contains("\"TestMethodName\":\"Login_Should_Work\"", line);
        Assert.Contains("\"Status\":\"Failed\"", line);
        Assert.DoesNotContain(secret, line);
    }

    [Fact]
    public void RunLogFile_Should_IgnoreWrites_After_Dispose()
    {
        // Arrange
        var file = new RunLogFile(Path.Combine(_directory, "run.log"));
        file.Dispose();

        // Act
        var exception = Record.Exception(() => file.Write("INFO", "late", "after the process exit hook"));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void FileLoggingService_Should_WriteToFile_And_PassEveryLineToTheInnerLogger()
    {
        // Arrange
        var inner = new RecordingLogger();
        var file = new RunLogFile(Path.Combine(_directory, "run.log"));
        var logger = LoggingServiceFactory.WithRunLog(inner, file, "ui-web-logs-{0:yyyy.MM.dd}");

        // Act
        logger.Info("info line");
        logger.Error("error line");
        logger.Debug("debug line");
        logger.Shutdown();
        var lines = ReadLines(file);

        // Assert
        Assert.Equal(["INFO info line", "ERROR error line", "DEBUG debug line"], inner.Lines);
        Assert.True(inner.ShutDown);
        Assert.Collection(lines,
            l => Assert.EndsWith("INFO  [ui-web] info line", l),
            l => Assert.EndsWith("ERROR [ui-web] error line", l),
            l => Assert.EndsWith("DEBUG [ui-web] debug line", l));
    }

    [Fact]
    public void WithRunLog_Should_ReturnTheLoggerUnchanged_When_ThereIsNoRunLog()
    {
        // Arrange
        var inner = new RecordingLogger();

        // Act
        var logger = LoggingServiceFactory.WithRunLog(inner, runLog: null, "api-logs-{0:yyyy.MM.dd}");

        // Assert
        Assert.Same(inner, logger);
    }

    [Theory]
    [InlineData("ui-web-logs-{0:yyyy.MM.dd}", "ui-web")]
    [InlineData("api-logs-{0:yyyy.MM.dd}", "api")]
    [InlineData("mobile", "mobile")]
    [InlineData("{0:yyyy}", "log")]
    public void CategoryFor_Should_ShortenTheIndexFormat(string indexFormat, string expected)
    {
        // Act
        var category = FileLoggingService.CategoryFor(indexFormat);

        // Assert
        Assert.Equal(expected, category);
    }
}
