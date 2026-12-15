using FluentAssertions;
using Prim.Time;
using Xunit;

namespace Prim.Tests.Time;

public sealed class PolicyGateTests
{
    [Fact]
    public void PolicyGate_TryConfigure_BeforeSeal_ReturnsTrueAndSealReturnsIt()
    {
        var gate = new PolicyGate();
        var policy = new ResyncPolicy(ResyncMode.Never, 0);

        gate.TryConfigure(policy).Should().BeTrue();
        gate.Seal().Should().Be(policy);
    }

    [Fact]
    public void PolicyGate_TryConfigure_AfterSeal_ReturnsFalseAndKeepsPolicy()
    {
        var gate = new PolicyGate();
        var first = new ResyncPolicy(ResyncMode.Periodic, 250);
        gate.TryConfigure(first);
        gate.Seal();

        gate.TryConfigure(new ResyncPolicy(ResyncMode.Never, 0)).Should().BeFalse();
        gate.Seal().Should().Be(first);
    }

    [Fact]
    public void PolicyGate_Seal_WithoutConfigure_ReturnsDefault()
    {
        var gate = new PolicyGate();

        gate.Seal().Should().Be(new ResyncPolicy(ResyncMode.Periodic, 500));
        ResyncPolicy.Default.Should().Be(new ResyncPolicy(ResyncMode.Periodic, 500));
    }
}
