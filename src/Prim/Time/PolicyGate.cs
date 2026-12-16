namespace Prim.Time;

/// <summary>Holds the resync policy until the UTC anchor seals it. Cold path; lock-guarded.</summary>
internal sealed class PolicyGate
{
    private readonly object _lock = new();
    private ResyncPolicy _policy = ResyncPolicy.Default;
    private bool _sealed;

    /// <summary>Stores <paramref name="policy"/>; returns <see langword="false"/> once sealed.</summary>
    public bool TryConfigure(in ResyncPolicy policy)
    {
        lock (_lock)
        {
            if (_sealed)
                return false;
            _policy = policy;
            return true;
        }
    }

    /// <summary>Seals the gate (idempotent) and returns the policy in force, <see cref="ResyncPolicy.Default"/> if none was set.</summary>
    public ResyncPolicy Seal()
    {
        lock (_lock)
        {
            _sealed = true;
            return _policy;
        }
    }
}
