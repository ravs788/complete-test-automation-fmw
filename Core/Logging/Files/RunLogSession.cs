namespace Core.Logging.Files;

/// <summary>
/// Opens a run log on first use and holds lines written before that (R66). <see cref="RunLog"/> keeps one per process;
/// tests create their own with a custom <c>open</c> function.
/// </summary>
/// <param name="open">Creates the file; may return null (turned off) or throw (treated as null).</param>
/// <param name="maxPending">Lines held before the file opens; later ones are counted and reported in one line.</param>
public sealed class RunLogSession(Func<RunLogFile?> open, int maxPending = 1000)
{
    private readonly object _gate = new();
    private readonly List<(DateTime At, string Level, string Category, string Message)> _pending = [];
    private int _dropped;
    private bool _opening;
    private bool _opened;
    private RunLogFile? _file;

    /// <summary>
    /// Opens the run log on first use and writes the held lines with their original times; null when it's turned off
    /// or couldn't be created.
    /// </summary>
    public RunLogFile? Current
    {
        get
        {
            lock (_gate)
            {
                // _opening: a call from inside open() (the lock is re-entrant) must not open a second file.
                if (_opened || _opening)
                {
                    return _file;
                }

                _opening = true;
                try
                {
                    _file = open();
                }
                catch
                {
                    _file = null;
                }
                finally
                {
                    _opening = false;
                    _opened = true;
                }

                foreach (var line in _pending)
                {
                    _file?.Write(line.Level, line.Category, line.Message, at: line.At);
                }
                if (_dropped > 0)
                {
                    _file?.Write("WARN", "framework", $"[RunLog] {_dropped} earlier line(s) not kept: more than {maxPending} were written before the log opened.");
                }
                _pending.Clear();
                _dropped = 0;
                return _file;
            }
        }
    }

    /// <summary>
    /// Writes a line to the open run log, or holds it until the log opens (including while it is being opened).
    /// Never opens the file itself.
    /// </summary>
    public void Write(string level, string category, string message)
    {
        lock (_gate)
        {
            if (_opened)
            {
                _file?.Write(level, category, message);
            }
            else if (_pending.Count < maxPending)
            {
                _pending.Add((DateTime.UtcNow, level, category, message));
            }
            else
            {
                _dropped++;
            }
        }
    }
}
