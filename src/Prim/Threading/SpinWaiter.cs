using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Prim.Threading;

/// <summary>
/// Per-caller wait strategy with no static or shared state. Mutable struct: keep it in a local
/// or a non-readonly field, never a <c>readonly</c> field or an <c>in</c> parameter.
/// <c>default(SpinWaiter)</c> behaves as <see cref="SpinPolicy.BusySpin"/>.
/// </summary>
public struct SpinWaiter
{
    private readonly SpinPolicy _policy;
    private int _count;

    /// <summary>Creates a waiter with the given policy.</summary>
    /// <param name="policy">A defined <see cref="SpinPolicy"/> value.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="policy"/> is not a defined value.</exception>
    public SpinWaiter(SpinPolicy policy)
    {
        if (policy != SpinPolicy.BusySpin && policy != SpinPolicy.SpinThenYield)
            throw new ArgumentOutOfRangeException(nameof(policy));

        _policy = policy;
        _count = 0;
    }

    /// <summary>Waits once according to the policy.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Wait()
    {
        if (_policy == SpinPolicy.BusySpin)
        {
            Thread.SpinWait(1);
            return;
        }

        Thread.SpinWait(8);
        if ((++_count & 255) == 0)
            Thread.Yield();
    }

    /// <summary>Resets the yield counter to zero.</summary>
    public void Reset() => _count = 0;
}
