using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Prim.Threading;

/// <summary>Pins the calling OS thread to one CPU. Fail-soft: never throws, reports a code.</summary>
public static partial class ThreadAffinity
{
    private const int WinAccessDenied = 5;
    private const int WinInvalidParameter = 87;
    private const int Eperm = 1;
    private const int Einval = 22;

    /// <summary>
    /// Pins the calling OS thread to <paramref name="cpu"/>. Indexes 0-63 only (processor groups are deferred).
    /// The OS validates the index against the process affinity; <c>Environment.ProcessorCount</c> is not used.
    /// On Windows the index is relative to the calling thread's current processor group (groups are deferred).
    /// </summary>
    /// <param name="cpu">Zero-based CPU index.</param>
    /// <returns>The outcome; <see cref="AffinityResult.Ok"/> when pinned.</returns>
    public static AffinityResult TryPin(int cpu)
    {
        if (cpu < 0)
            return AffinityResult.InvalidCpu;
        if (cpu > 63)
            return AffinityResult.Unsupported;

        try
        {
            if (OperatingSystem.IsWindows())
                return PinWindows(cpu);
            if (OperatingSystem.IsLinux())
                return PinLinux(cpu);
            return AffinityResult.Unsupported;
        }
        catch (Exception)
        {
            return AffinityResult.ApiError;
        }
    }

    [SupportedOSPlatform("windows")]
    private static AffinityResult PinWindows(int cpu)
    {
        if (cpu >= IntPtr.Size * 8)
            return AffinityResult.Unsupported;

        var previous = SetThreadAffinityMask(GetCurrentThread(), (nuint)(1UL << cpu));
        if (previous != 0)
            return AffinityResult.Ok;

        return Marshal.GetLastPInvokeError() switch
        {
            WinAccessDenied => AffinityResult.Denied,
            WinInvalidParameter => AffinityResult.InvalidCpu,
            _ => AffinityResult.ApiError,
        };
    }

    [SupportedOSPlatform("linux")]
    private static unsafe AffinityResult PinLinux(int cpu)
    {
        ulong mask = 1UL << cpu;
        if (sched_setaffinity(0, 8, &mask) == 0)
            return AffinityResult.Ok;

        return Marshal.GetLastPInvokeError() switch
        {
            Eperm => AffinityResult.Denied,
            Einval => AffinityResult.InvalidCpu,
            _ => AffinityResult.ApiError,
        };
    }

    [SupportedOSPlatform("windows")]
    [LibraryImport("kernel32")]
    private static partial nint GetCurrentThread();

    [SupportedOSPlatform("windows")]
    [LibraryImport("kernel32", SetLastError = true)]
    private static partial nuint SetThreadAffinityMask(nint thread, nuint mask);

    [SupportedOSPlatform("linux")]
    [LibraryImport("libc", SetLastError = true)]
    private static unsafe partial int sched_setaffinity(int pid, nuint cpusetsize, ulong* mask);
}
