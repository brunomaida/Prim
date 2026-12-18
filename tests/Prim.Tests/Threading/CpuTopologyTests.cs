using System;
using FluentAssertions;
using Prim.Threading;
using Xunit;

namespace Prim.Tests.Threading;

public sealed class CpuTopologyTests
{
    [Fact]
    public void CpuTopology_LogicalCount_IsAtLeastProcessorCount()
    {
        var count = CpuTopology.LogicalCount;

        count.Should().BeGreaterThan(0);
        count.Should().BeGreaterThanOrEqualTo(Environment.ProcessorCount);
    }

    [Fact]
    public void CpuTopology_QueryNative_OnWindowsAndLinux_ReturnsPositive()
    {
        if (!OperatingSystem.IsWindows() && !OperatingSystem.IsLinux())
            return;

        CpuTopology.QueryNative().Should().BeGreaterThan(0);
    }
}
