namespace Prim.Time;

/// <summary>
/// Injectable time source. Reads are allocation-free and make no syscall where QPC/vDSO is user-mode (invariant TSC);
/// hosts without one (some VMs, Linux hpet/xen clock sources) enter the kernel or hypervisor.
/// </summary>
public interface IClock
{
    /// <summary>Monotonic high-resolution ticks, in <see cref="HfClock.Frequency"/> units.</summary>
    long NowTicks { get; }

    /// <summary>UTC nanoseconds since the Unix epoch. Never decreases.</summary>
    long UtcNanos { get; }
}
