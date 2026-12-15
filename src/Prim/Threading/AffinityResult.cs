namespace Prim.Threading;

/// <summary>Outcome of <see cref="ThreadAffinity.TryPin"/>.</summary>
public enum AffinityResult : byte
{
    /// <summary>The calling thread is pinned to the CPU.</summary>
    Ok,

    /// <summary>The CPU index is negative or the OS rejected it (outside the process affinity).</summary>
    InvalidCpu,

    /// <summary>The index does not fit the affinity mask, or the OS has no supported API.</summary>
    Unsupported,

    /// <summary>The OS denied the request (permissions).</summary>
    Denied,

    /// <summary>The API failed for another reason, or was not found.</summary>
    ApiError,
}
