namespace Tests.Infrastructure;

/// <summary>
/// The auth headers a test's cleanups share: one token request for all of them (R74). A request that failed is never
/// reused, and <c>fresh: true</c> (after the API rejected the token) always asks again (R76).
/// </summary>
public sealed class CleanupAuth(Func<Task<IReadOnlyDictionary<string, string>>> request)
{
    private readonly object _gate = new();
    private Task<IReadOnlyDictionary<string, string>>? _current;

    public Task<IReadOnlyDictionary<string, string>> GetAsync(bool fresh)
    {
        lock (_gate)
        {
            if (fresh || _current is null || _current.IsFaulted || _current.IsCanceled)
            {
                _current = request();
            }
            return _current;
        }
    }
}
