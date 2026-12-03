namespace Core.Composition;

/// <summary>Serializes run initialization and prevents replacing services after a successful configuration.</summary>
internal sealed class RunInitialization
{
    private readonly object _gate = new();
    private bool _started;

    public T Initialize<T>(Func<T> configure)
    {
        lock (_gate)
        {
            if (_started)
            {
                throw new InvalidOperationException("The framework is already configured for this process. Configure once before creating fixtures or services.");
            }
            _started = true;
            try { return configure(); }
            catch
            {
                _started = false;
                throw;
            }
        }
    }
}
