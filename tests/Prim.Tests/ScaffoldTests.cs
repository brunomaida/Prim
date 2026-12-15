using System.Linq;
using System.Reflection;
using FluentAssertions;
using Xunit;

namespace Prim.Tests;

public sealed class ScaffoldTests
{
    [Fact]
    public void PrimAssembly_ReferencedAssemblies_AreBclOnly()
    {
        var refs = Assembly.Load("Prim").GetReferencedAssemblies().Select(a => a.Name);

        refs.Should().OnlyContain(n => n == "netstandard" || n == "mscorlib" || n!.StartsWith("System."));
    }
}
