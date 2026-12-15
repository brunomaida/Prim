namespace Prim.Threading;

/// <summary>Wait behaviour of a <see cref="SpinWaiter"/>.</summary>
public enum SpinPolicy : byte
{
    /// <summary>Spin only; never yields the thread.</summary>
    BusySpin,

    /// <summary>Spin, and yield the thread once every 256 waits.</summary>
    SpinThenYield,
}
