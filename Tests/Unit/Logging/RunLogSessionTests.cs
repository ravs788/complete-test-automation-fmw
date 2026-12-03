using Core.Logging;
using Core.Logging.Files;

namespace Tests.Unit.Logging;

public sealed class RunLogSessionTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), $"runlog-session-tests-{Guid.NewGuid():N}");

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private RunLogFile NewFile() => new(Path.Combine(_directory, $"{Guid.NewGuid():N}.log"));

    private static string[] Close(RunLogFile file)
    {
        file.Dispose();
        return File.ReadAllLines(file.Path);
    }

    [Fact]
    public void Write_Should_NotOpenTheFile()
    {
        // Arrange
        var opened = false;
        var session = new RunLogSession(() => { opened = true; return null; });

        // Act
        session.Write("INFO", "framework", "[Providers] Logging=console");

        // Assert
        Assert.False(opened);
    }

    [Fact]
    public void Current_Should_WriteHeldLinesFirst_WithTheirOriginalTimes()
    {
        // Arrange
        var file = NewFile();
        var session = new RunLogSession(() => file);
        session.Write("INFO", "framework", "held line");
        var writtenBy = DateTime.UtcNow;
        Thread.Sleep(20); // not synchronization: makes "now" visibly later than the held line's time

        // Act
        var current = session.Current;
        session.Write("INFO", "api", "later line");
        var lines = Close(file);

        // Assert
        Assert.Same(file, current);
        Assert.EndsWith("INFO  [framework] held line", lines[0]);
        Assert.EndsWith("INFO  [api] later line", lines[1]);
        var heldAt = DateTime.Parse(lines[0][..24], null, System.Globalization.DateTimeStyles.AdjustToUniversal);
        Assert.True(heldAt <= writtenBy, $"held line shows {heldAt:O}, after it was written ({writtenBy:O})");
    }

    [Fact]
    public void Current_Should_ReportHowManyLinesWereDropped_When_MoreThanTheLimitWereHeld()
    {
        // Arrange
        var file = NewFile();
        var session = new RunLogSession(() => file, maxPending: 2);
        for (var i = 0; i < 5; i++)
        {
            session.Write("INFO", "framework", $"line {i}");
        }

        // Act
        _ = session.Current;
        var lines = Close(file);

        // Assert
        Assert.Equal(3, lines.Length);
        Assert.EndsWith("line 0", lines[0]);
        Assert.EndsWith("line 1", lines[1]);
        Assert.Contains("3 earlier line(s) not kept", lines[2]);
    }

    [Fact]
    public void Current_Should_KeepLinesWrittenWhileTheFileIsBeingOpened()
    {
        // Arrange
        var file = NewFile();
        RunLogSession session = null!;
        session = new RunLogSession(() =>
        {
            session.Write("WARN", "framework", "written during open");
            Assert.Null(session.Current); // re-entrant call: no second open
            return file;
        });

        // Act
        _ = session.Current;
        var lines = Close(file);

        // Assert
        Assert.EndsWith("WARN  [framework] written during open", Assert.Single(lines));
    }

    [Fact]
    public void Current_Should_BeNull_And_DropLines_When_OpenThrows()
    {
        // Arrange
        var calls = 0;
        var session = new RunLogSession(() => { calls++; throw new IOException("disk full"); });
        session.Write("INFO", "framework", "held");

        // Act
        var first = session.Current;
        var second = session.Current;
        var exception = Record.Exception(() => session.Write("INFO", "framework", "after"));

        // Assert
        Assert.Null(first);
        Assert.Null(second);
        Assert.Equal(1, calls);
        Assert.Null(exception);
    }

    [Fact]
    public void Create_Should_ReturnNull_When_Disabled()
    {
        // Act
        var file = RunLog.Create(new FileLogSection { Enabled = false }, _directory, "Tests", DateTime.UtcNow, 42);

        // Assert
        Assert.Null(file);
        Assert.False(Directory.Exists(Path.Combine(_directory, "TestResults")));
    }

    [Fact]
    public void Create_Should_NameTheFileAfterProjectTimeAndProcess_UnderARelativeDirectory()
    {
        // Arrange
        var started = new DateTime(2026, 12, 3, 6, 47, 37, DateTimeKind.Utc);

        // Act
        var file = RunLog.Create(new FileLogSection { Directory = "TestResults/logs" }, _directory, "Tests", started, 16765)!;
        var lines = Close(file);

        // Assert
        Assert.Equal(Path.GetFullPath(Path.Combine(_directory, "TestResults", "logs", "Tests-20261203-064737-16765.log")), file.Path);
        Assert.Equal("# Test run log: Tests", lines[0]);
        Assert.Equal("# Started (UTC): 2026-12-03 06:47:37", lines[1]);
    }

    [Fact]
    public void Create_Should_UseAnAbsoluteDirectoryAsIs()
    {
        // Arrange
        var absolute = Path.Combine(_directory, "absolute");

        // Act
        var file = RunLog.Create(new FileLogSection { Directory = absolute }, "/ignored/root", "Tests", DateTime.UtcNow, 1)!;
        file.Dispose();

        // Assert
        Assert.StartsWith(Path.GetFullPath(absolute), file.Path);
    }

    [Fact]
    public void Create_Should_KeepOnlyTheNewestLogsOfTheSameProject()
    {
        // Arrange
        Directory.CreateDirectory(_directory);
        for (var i = 0; i < 4; i++)
        {
            var old = Path.Combine(_directory, $"Tests-2026120{i + 1}-000000-{i}.log");
            File.WriteAllText(old, "old");
            File.SetLastWriteTimeUtc(old, new DateTime(2026, 12, i + 1, 0, 0, 0, DateTimeKind.Utc));
        }
        File.WriteAllText(Path.Combine(_directory, "Tests.Unit-20261201-000000-9.log"), "other project");
        File.WriteAllText(Path.Combine(_directory, "notes.log"), "not a run log");

        // Act
        RunLog.Create(new FileLogSection { Directory = _directory, KeepLast = 3 }, "/ignored", "Tests", DateTime.UtcNow, 99)!.Dispose();
        var names = Directory.GetFiles(_directory).Select(Path.GetFileName).Order().ToArray();

        // Assert: the two newest old logs + the new one; other files untouched.
        Assert.Equal(5, names.Length);
        Assert.Contains("Tests-20261203-000000-2.log", names);
        Assert.Contains("Tests-20261204-000000-3.log", names);
        Assert.DoesNotContain("Tests-20261201-000000-0.log", names);
        Assert.DoesNotContain("Tests-20261202-000000-1.log", names);
        Assert.Contains("Tests.Unit-20261201-000000-9.log", names);
        Assert.Contains("notes.log", names);
    }
}
