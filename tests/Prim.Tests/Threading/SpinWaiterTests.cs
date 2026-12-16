using System;
using System.Reflection;
using FluentAssertions;
using Prim.Threading;
using Xunit;

namespace Prim.Tests.Threading;

public sealed class SpinWaiterTests
{
    [Fact]
    public void SpinWaiter_HasNoStaticFields()
    {
        var fields = typeof(SpinWaiter).GetFields(
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        fields.Should().BeEmpty();
    }

    [Fact]
    public void SpinWaiter_IsValueType()
    {
        typeof(SpinWaiter).IsValueType.Should().BeTrue();
    }

    [Fact]
    public void SpinWaiter_UndefinedPolicy_Throws()
    {
        var act = () => new SpinWaiter((SpinPolicy)7);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void SpinWaiter_SpinThenYield_1024Waits_Complete()
    {
        var waiter = new SpinWaiter(SpinPolicy.SpinThenYield);

        for (var i = 0; i < 1024; i++)
            waiter.Wait();

        ReadCount(waiter).Should().Be(1024);

        waiter.Reset();

        ReadCount(waiter).Should().Be(0);
    }

    [Fact]
    public void SpinWaiter_Default_WaitsAsBusySpin()
    {
        var waiter = default(SpinWaiter);

        for (var i = 0; i < 1024; i++)
            waiter.Wait();

        ReadCount(waiter).Should().Be(0);
    }

    [Theory]
    [InlineData(SpinPolicy.BusySpin)]
    [InlineData(SpinPolicy.SpinThenYield)]
    public void SpinWaiter_Wait_AllocatesNothing(SpinPolicy policy)
    {
        var waiter = new SpinWaiter(policy);
        waiter.Wait();

        var before = GC.GetAllocatedBytesForCurrentThread();
        for (var i = 0; i < 1024; i++)
            waiter.Wait();
        var after = GC.GetAllocatedBytesForCurrentThread();

        (after - before).Should().Be(0);
    }

    private static int ReadCount(SpinWaiter waiter) =>
        (int)CountField.GetValue(waiter)!;

    private static readonly FieldInfo CountField =
        typeof(SpinWaiter).GetField("_count", BindingFlags.Instance | BindingFlags.NonPublic)!;
}
