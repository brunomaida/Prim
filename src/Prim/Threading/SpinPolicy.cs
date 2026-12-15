namespace Prim.Threading;

/// <summary>Wait behaviour of a <see cref="SpinWaiter"/>.</summary>
public enum SpinPolicy : byte
{
    /// <summary>
    /// Spin only; never yields the thread.
    /// Use only on a dedicated core; use SpinThenYield on shared or single-CPU hosts.
    /// </summary>
    BusySpin,

    /// <summary>Spin, and yield the thread once every 256 waits.</summary>
    SpinThenYield,
}
