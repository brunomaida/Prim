using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace Prim.Tests.Architecture;

/// <summary>Regex scans over repo source files, used by the architecture invariant tests.</summary>
internal static class SourceScan
{
    // Known gap: a "//" inside a string literal is stripped too (e.g. "http://x"), which can hide a violation after it.
    private static readonly Regex LineComment = new("//.*$", RegexOptions.Compiled);

    /// <summary>Repository root, taken from the <c>PrimRepoRoot</c> assembly metadata.</summary>
    public static string RepoRoot { get; } = ResolveRepoRoot();

    /// <summary>Returns each line (1-based) of <paramref name="sourceText"/> that matches any pattern, after stripping <c>//</c> comments.</summary>
    public static IReadOnlyList<(int Line, string Text)> FindViolations(string sourceText, params Regex[] patterns)
    {
        var hits = new List<(int, string)>();
        var lines = sourceText.Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            var code = LineComment.Replace(lines[i].TrimEnd('\r'), string.Empty);
            if (patterns.Any(p => p.IsMatch(code)))
                hits.Add((i + 1, code.Trim()));
        }
        return hits;
    }

    /// <summary>
    /// Lists repo-relative <c>*.cs</c> files under <paramref name="relativeDir"/> (skipping bin and obj) that match a pattern.
    /// Throws unless the directory exists and holds a <c>*.csproj</c>, so a wrong path cannot pass vacuously.
    /// </summary>
    public static IReadOnlyList<string> FilesWithViolations(string relativeDir, string[] exemptRelativePaths, params Regex[] patterns) =>
        FilesWithViolations(RepoRoot, relativeDir, exemptRelativePaths, patterns);

    /// <summary>Same as the repo-root overload, with an explicit root so the walk itself can be tested on a temp tree.</summary>
    public static IReadOnlyList<string> FilesWithViolations(string root, string relativeDir, string[] exemptRelativePaths, params Regex[] patterns)
    {
        var dir = Path.Combine(root, relativeDir);
        if (!Directory.Exists(dir) || !Directory.EnumerateFiles(dir, "*.csproj", SearchOption.AllDirectories).Any())
            throw new InvalidOperationException($"Scan root '{relativeDir}' is missing or holds no *.csproj: {dir}");

        var exempt = new HashSet<string>(exemptRelativePaths.Select(Normalize), StringComparer.OrdinalIgnoreCase);
        var result = new List<string>();
        foreach (var file in Directory.EnumerateFiles(dir, "*.cs", SearchOption.AllDirectories))
        {
            var rel = Normalize(Path.GetRelativePath(dir, file));
            if (IsBuildOutput(rel) || exempt.Contains(rel))
                continue;
            if (FindViolations(File.ReadAllText(file), patterns).Count > 0)
                result.Add(Normalize(Path.GetRelativePath(root, file)));
        }
        return result;
    }

    private static bool IsBuildOutput(string rel) =>
        rel.Split('/').Any(s => s.Equals("bin", StringComparison.OrdinalIgnoreCase) || s.Equals("obj", StringComparison.OrdinalIgnoreCase));

    private static string Normalize(string path) => path.Replace('\\', '/');

    private static string ResolveRepoRoot()
    {
        var value = typeof(SourceScan).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>()
            .SingleOrDefault(a => a.Key == "PrimRepoRoot")?.Value
            ?? throw new InvalidOperationException("Assembly metadata 'PrimRepoRoot' is missing.");
        return Path.GetFullPath(value);
    }
}
