using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.IO.Compression;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using FluentAssertions;
using Xunit;

namespace Prim.Tests.Architecture;

/// <summary>Architecture invariants A2-A7, A10 and A11 (spec 5.4). Source scans carry positive controls.</summary>
public sealed class ArchitectureTests
{
    private static readonly string[] BannedInstrumentNames =
        ["Meter", "Counter", "Histogram", "UpDownCounter", "Instrument", "Measurement", "Gauge", "ObservableGauge"];

    // Brief-mandated: Assembly.Load("Prim") and the hard-coded scan dirs cannot fail on a rename here; the A11 csproj checks cover that.
    private static Assembly PrimAssembly => Assembly.Load("Prim");

    private static string[] ReferencedNames() =>
        PrimAssembly.GetReferencedAssemblies().Select(a => a.Name ?? string.Empty).ToArray();

    private static void Hits(string fixture, Regex pattern, int expected) =>
        SourceScan.FindViolations(fixture, pattern).Should().HaveCount(expected);

    [Fact, Trait("Category", "Architecture")]
    public void A2_ReferencedAssemblies_AreBclOnly()
    {
        ReferencedNames().Should().OnlyContain(
            n => n == "netstandard" || n == "mscorlib" || n == "System" || n.StartsWith("System.", StringComparison.Ordinal));
    }

    [Fact, Trait("Category", "Architecture")]
    public void A2_PackedNuspec_HasNoDependencies()
    {
        var config = typeof(ArchitectureTests).Assembly.GetCustomAttribute<AssemblyConfigurationAttribute>()?.Configuration;
        config.Should().NotBeNullOrEmpty();

        var tmp = Path.Combine(Path.GetTempPath(), "prim-a2-" + Guid.NewGuid().ToString("N"));
        var outDir = Path.Combine(tmp, "out");
        var nuspecDir = Path.Combine(tmp, "nuspec");
        Directory.CreateDirectory(outDir);
        Directory.CreateDirectory(nuspecDir);

        try
        {
            var psi = new ProcessStartInfo(Environment.GetEnvironmentVariable("DOTNET_HOST_PATH") ?? "dotnet")
            {
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            // Idle MSBuild nodes and the Roslyn server inherit the redirected pipes and hold EOF open for ~15 min.
            psi.Environment["MSBUILDDISABLENODEREUSE"] = "1";
            psi.Environment["DOTNET_CLI_USE_MSBUILD_SERVER"] = "0";
            psi.Environment["UseSharedCompilation"] = "false";
            psi.ArgumentList.Add("pack");
            psi.ArgumentList.Add(Path.Combine(SourceScan.RepoRoot, "src", "Prim", "Prim.csproj"));
            psi.ArgumentList.Add("-c");
            psi.ArgumentList.Add(config!);
            psi.ArgumentList.Add("--no-build");
            psi.ArgumentList.Add("-o");
            psi.ArgumentList.Add(outDir);
            psi.ArgumentList.Add("-p:NuspecOutputPath=" + nuspecDir + Path.DirectorySeparatorChar);

            using var proc = Process.Start(psi)!;
            var log = new System.Text.StringBuilder();
            proc.OutputDataReceived += (_, e) => { lock (log) log.AppendLine(e.Data); };
            proc.ErrorDataReceived += (_, e) => { lock (log) log.AppendLine(e.Data); };
            proc.BeginOutputReadLine();
            proc.BeginErrorReadLine();
            var finished = proc.WaitForExit(TimeSpan.FromMinutes(3));
            if (!finished)
                proc.Kill(entireProcessTree: true);
            finished.Should().BeTrue("dotnet pack must finish");
            proc.WaitForExit(TimeSpan.FromSeconds(30)).Should().BeTrue("output streams must close");
            proc.ExitCode.Should().Be(0, log.ToString());

            var nupkg = Directory.GetFiles(outDir, "Prim.*.nupkg").Should().ContainSingle().Subject;
            using var zip = ZipFile.OpenRead(nupkg);
            var entry = zip.Entries.Single(e => e.FullName == "Prim.nuspec");
            using var stream = entry.Open();
            var doc = XDocument.Load(stream);

            doc.Descendants().Where(e => e.Name.LocalName == "dependency").Should().BeEmpty();
        }
        finally
        {
            try { Directory.Delete(tmp, recursive: true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
    }

    [Fact, Trait("Category", "Architecture")]
    public void FilesWithViolations_TempTree_HonoursExemptionsAndBinObj()
    {
        var root = Path.Combine(Path.GetTempPath(), "prim-scan-" + Guid.NewGuid().ToString("N"));
        var violation = "var t = " + "DateTime." + "Now;";
        var pattern = new Regex(@"\bDateTime\.Now\b");

        try
        {
            var src = Path.Combine(root, "src");
            Directory.CreateDirectory(Path.Combine(src, "bin"));
            Directory.CreateDirectory(Path.Combine(src, "obj"));
            Directory.CreateDirectory(Path.Combine(src, "Sub"));
            File.WriteAllText(Path.Combine(src, "X.csproj"), "<Project />");
            File.WriteAllText(Path.Combine(src, "Sub", "Bad.cs"), violation);
            File.WriteAllText(Path.Combine(src, "bin", "Ignored.cs"), violation);
            File.WriteAllText(Path.Combine(src, "obj", "Ignored.cs"), violation);

            SourceScan.FilesWithViolations(root, "src", [], pattern).Should().Equal("src/Sub/Bad.cs");
            SourceScan.FilesWithViolations(root, "src", ["Sub/Bad.cs"], pattern).Should().BeEmpty();
            FluentActions.Invoking(() => SourceScan.FilesWithViolations(root, "missing", [], pattern))
                .Should().Throw<InvalidOperationException>();
        }
        finally
        {
            try { Directory.Delete(root, recursive: true); } catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        }
    }

    [Fact, Trait("Category", "Architecture")]
    public void A3_DateTimeUtcNow_OnlyInUtcAnchor_WithPositiveControl()
    {
        var utcNow = new Regex(@"\bDateTime(?:Offset)?\.UtcNow\b");
        var usingStatic = new Regex(@"using\s+static\s+System\.DateTime(?:Offset)?\s*;");

        Hits("var t = " + "DateTime." + "UtcNow;", utcNow, 1);
        Hits("var t = " + "DateTimeOffset." + "UtcNow;", utcNow, 1);
        Hits("using static " + "System.DateTime;", usingStatic, 1);

        SourceScan.FilesWithViolations("src/Prim", ["Time/UtcAnchor.cs"], utcNow, usingStatic).Should().BeEmpty();
    }

    [Fact, Trait("Category", "Architecture")]
    public void A3_DateTimeNowOrToday_NeverInRepoSource_WithPositiveControl()
    {
        var nowOrToday = new Regex(@"\bDateTime(?:Offset)?\.(?:Now|Today)\b");

        Hits("var t = " + "DateTime." + "Now;", nowOrToday, 1);
        Hits("var t = " + "DateTime." + "Today;", nowOrToday, 1);
        Hits("var t = " + "DateTimeOffset." + "Now;", nowOrToday, 1);

        foreach (var dir in new[] { "src", "tests", "benchmarks" })
            SourceScan.FilesWithViolations(dir, [], nowOrToday).Should().BeEmpty(dir);
    }

    [Fact, Trait("Category", "Architecture")]
    public void A3_TryConfigure_NeverInLibrarySource()
    {
        var tryConfigure = new Regex(@"\bHfClock\.TryConfigure\s*\(");

        Hits("HfClock." + "TryConfigure(p);", tryConfigure, 1);

        SourceScan.FilesWithViolations("src/Prim", [], tryConfigure).Should().BeEmpty();
    }

    [Fact, Trait("Category", "Architecture")]
    public void A4_NativeMemory_OnlyInNativeBuffer_WithPositiveControl()
    {
        var member = new Regex(@"\bNativeMemory\.");
        var usingStatic = new Regex(@"using\s+static\s+System\.Runtime\.InteropServices\.NativeMemory\s*;");

        Hits("Native" + "Memory.Alloc(8);", member, 1);
        Hits("using static " + "System.Runtime.InteropServices.NativeMemory;", usingStatic, 1);

        SourceScan.FilesWithViolations("src/Prim", ["Buffers/NativeBuffer.cs"], member, usingStatic).Should().BeEmpty();
    }

    [Fact, Trait("Category", "Architecture")]
    public void A5_PrimTypes_HaveNoFinalizers()
    {
        HasFinalizer(typeof(Fixture)).Should().BeTrue("the positive control declares a finalizer");

        PrimAssembly.GetTypes().Where(HasFinalizer).Should().BeEmpty();
    }

    [Fact, Trait("Category", "Architecture")]
    public void A6_ReferencedAssemblies_ExcludeSystemLinq()
    {
        ReferencedNames().Should().NotContain(
            n => n == "System.Linq" || n.StartsWith("System.Linq.", StringComparison.Ordinal));
    }

    [Fact, Trait("Category", "Architecture")]
    public void A7_Names_AvoidBclInstrumentsAndReservedAffixes()
    {
        var asm = PrimAssembly;
        var asmName = asm.GetName().Name!;

        asm.GetExportedTypes()
            .Select(t => StripArity(t.Name))
            .Should().NotContain(BannedInstrumentNames);

        asmName.Should().NotStartWith("Libs.").And.NotStartWith("Core").And.NotStartWith("XTR.");
        asmName.Should().NotEndWith(".Contracts").And.NotEndWith(".Host").And.NotEndWith(".Service").And.NotEndWith(".Bench");

        asm.GetTypes().Select(t => t.Namespace).Where(ns => ns is not null).Distinct()
            .Should().NotContain(ns => ns!.StartsWith("Libs.", StringComparison.Ordinal)
                                       || ns.StartsWith("Core", StringComparison.Ordinal)
                                       || ns.StartsWith("XTR.", StringComparison.Ordinal));
    }

    [Fact, Trait("Category", "Architecture")]
    public void A10_PublicApiSnapshot_IsEnforcedAtBuild()
    {
        var csproj = LoadPrimCsproj();

        var warningsAsErrors = csproj.Descendants("WarningsAsErrors").Select(e => e.Value).ToArray();
        warningsAsErrors.Should().Contain(v => v.Contains("RS0016") && v.Contains("RS0017"));

        csproj.Descendants("PackageReference")
            .Should().Contain(e => (string?)e.Attribute("Include") == "Microsoft.CodeAnalysis.PublicApiAnalyzers"
                                   && (string?)e.Attribute("PrivateAssets") == "all");

        var additional = csproj.Descendants("AdditionalFiles").Select(e => (string?)e.Attribute("Include")).ToArray();
        additional.Should().Contain("PublicAPI.Shipped.txt").And.Contain("PublicAPI.Unshipped.txt");
    }

    [Fact, Trait("Category", "Architecture")]
    public void A11_PackageId_AssemblyName_RootNamespace_DirName_AreEqual()
    {
        var csproj = LoadPrimCsproj();

        foreach (var prop in new[] { "PackageId", "AssemblyName", "RootNamespace" })
            csproj.Descendants(prop).Select(e => e.Value).Should().Equal("Prim");

        Path.GetFileName(Path.GetDirectoryName(PrimCsprojPath())).Should().Be("Prim");

        PrimAssembly.GetExportedTypes()
            .Select(t => t.Namespace)
            .Should().NotContain(ns => ns != "Prim" && (ns == null || !ns.StartsWith("Prim.", StringComparison.Ordinal)));
    }

    private static string PrimCsprojPath() => Path.Combine(SourceScan.RepoRoot, "src", "Prim", "Prim.csproj");

    private static XElement LoadPrimCsproj() => XDocument.Load(PrimCsprojPath()).Root!;

    private static string StripArity(string name)
    {
        var i = name.IndexOf('`');
        return i < 0 ? name : name[..i];
    }

    private static bool HasFinalizer(Type t) =>
        t.GetMethod("Finalize", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly) is not null;

    private sealed class Fixture
    {
        ~Fixture() { }
    }
}
