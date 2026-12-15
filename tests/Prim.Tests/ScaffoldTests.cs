using System.Reflection;
using FluentAssertions;
using Xunit;

namespace Prim.Tests;

public sealed class ScaffoldTests
{
    [Fact]
    [Trait("Category", "Unit")]
    public void PrimAssembly_Loads_NamedPrim()
    {
        var name = Assembly.Load("Prim").GetName().Name;

        name.Should().Be("Prim");
    }
}
