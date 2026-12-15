using System;
using System.Diagnostics;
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
        if (!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux())
            return;

        var mask = (ulong)(nint)Process.GetCurrentProcess().ProcessorAffinity;
        var limit = Math.Min(64, IntPtr.Size * 8);
        var cpu = -1;
        for (var i = 0; i < limit; i++)
        {
            if ((mask & (1UL << i)) == 0) { cpu = i; break; }
        }
        if (cpu < 0)
            return;

        PinOnDedicatedThread(cpu).Should().Be(AffinityResult.InvalidCpu);
    }

    [Fact]
    public void ThreadAffinity_Cpu0_ReturnsOkOnWindowsAndLinux()
    {
        var expected = OperatingSystem.IsWindows() || OperatingSystem.IsLinux()
            ? AffinityResult.Ok
            : AffinityResult.Unsupported;

        PinOnDedicatedThread(0).Should().Be(expected);
    }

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
