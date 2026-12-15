using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Numerics;
using System.Threading;
using FluentAssertions;
using Prim.Threading;
using Xunit;

namespace Prim.Tests.Threading;

public sealed class ThreadAffinityTests
{
    private static AffinityResult PinOnDedicatedThread(int cpu)
    {
        var result = AffinityResult.ApiError;
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try { result = ThreadAffinity.TryPin(cpu); }
            catch (Exception ex) { error = ex; }
        });
        thread.Start();
        thread.Join();
        error.Should().BeNull();
        return result;
    }

    [Fact]
    public void ThreadAffinity_Cpu64_ReturnsUnsupported()
    {
        PinOnDedicatedThread(64).Should().Be(AffinityResult.Unsupported);
    }

    [Fact]
    public void ThreadAffinity_NegativeCpu_ReturnsInvalidCpu()
    {
        PinOnDedicatedThread(-1).Should().Be(AffinityResult.InvalidCpu);
    }

    [Fact]
    public void ThreadAffinity_CpuOutsideProcessAffinity_ReturnsInvalidCpu()
    {
        var cpu = FindRejectedCpu();
        if (cpu < 0)
            return;

        PinOnDedicatedThread(cpu).Should().Be(AffinityResult.InvalidCpu);
    }

    [Fact]
    public void ThreadAffinity_FirstAllowedCpu_ReturnsOk()
    {
        var expected = OperatingSystem.IsWindows() || OperatingSystem.IsLinux()
            ? AffinityResult.Ok
            : AffinityResult.Unsupported;

        var cpu = FirstAllowedCpu();
        if (cpu < 0)
            return;

        PinOnDedicatedThread(cpu).Should().Be(expected);
    }

    // Lowest CPU in the process affinity. 0 when the mask is unavailable on Windows (more than 64 CPUs);
    // -1 on Linux when the mask is empty (cpuset only at CPUs >= 64): no CPU in 0-63 can be pinned.
    private static int FirstAllowedCpu()
    {
        if (!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux())
            return 0;

        var mask = (ulong)(nint)Process.GetCurrentProcess().ProcessorAffinity;
        if (mask == 0)
            return OperatingSystem.IsLinux() ? -1 : 0;

        return BitOperations.TrailingZeroCount(mask);
    }

    // A CPU index the OS must reject, or -1 when none can be derived on this host.
    private static int FindRejectedCpu()
    {
        if (OperatingSystem.IsWindows())
        {
            // Windows: an index outside the process mask fails with Win32 error 87.
            var mask = (ulong)(nint)Process.GetCurrentProcess().ProcessorAffinity;
            if (mask == 0)
                return -1;
            var limit = Math.Min(64, IntPtr.Size * 8);
            for (var i = 0; i < limit; i++)
            {
                if ((mask & (1UL << i)) == 0)
                    return i;
            }
            return -1;
        }

        if (OperatingSystem.IsLinux())
        {
            // Linux: a clear bit in the process mask is not invalid (the thread may widen within its cpuset).
            // The first index past the possible CPUs is always EINVAL.
            try
            {
                var text = File.ReadAllText("/sys/devices/system/cpu/possible").Trim();
                var cut = text.LastIndexOfAny(['-', ',']);
                var highest = int.Parse(cut < 0 ? text : text[(cut + 1)..], CultureInfo.InvariantCulture);
                var probe = highest + 1;
                return probe < 64 ? probe : -1;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        return -1;
    }

    // Smoke test only: asserts no throw and a defined result, not a specific outcome.
    [Theory]
    [InlineData(int.MinValue)]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(63)]
    [InlineData(64)]
    [InlineData(int.MaxValue)]
    public void ThreadAffinity_TryPin_NeverThrows(int cpu)
    {
        var result = PinOnDedicatedThread(cpu);

        Enum.IsDefined(result).Should().BeTrue();
    }
}
