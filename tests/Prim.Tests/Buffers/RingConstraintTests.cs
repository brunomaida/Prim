using System;
using System.Reflection;
using FluentAssertions;
using Prim.Buffers;
using Xunit;

namespace Prim.Tests.Buffers;

public sealed class RingConstraintTests
{
    [Theory]
    [Trait("Category", "Architecture")]
    [InlineData(typeof(SpscRing<>))]
    [InlineData(typeof(MpscRing<>))]
    public void A9_RingT_IsUnmanaged(Type ring)
    {
        Type t = ring.GetGenericArguments()[0];

        t.GenericParameterAttributes.HasFlag(GenericParameterAttributes.NotNullableValueTypeConstraint).Should().BeTrue();
        t.GetCustomAttributesData().Should().Contain(a => a.AttributeType.Name == "IsUnmanagedAttribute");
    }
}
