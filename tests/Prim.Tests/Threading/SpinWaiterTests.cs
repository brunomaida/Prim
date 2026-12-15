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

        waiter.Reset();
        waiter.Wait();
    }

    [Fact]
    public void SpinWaiter_Default_WaitsAsBusySpin()
    {
        var waiter = default(SpinWaiter);

        for (var i = 0; i < 1024; i++)
            waiter.Wait();
    }
}
