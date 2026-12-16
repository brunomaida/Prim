using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Prim.Threading;

/// <summary>Host CPU topology. Fail-soft: never throws.</summary>
public static partial class CpuTopology
{
    private const ushort AllProcessorGroups = 0xFFFF;
    private const int ScNprocessorsOnln = 84; // glibc and musl

    private static readonly int s_logicalCount = QueryLogicalCount();

    /// <summary>
    /// Active logical processors in the system, read once. This is not the count this process may use
    /// (<see cref="Environment.ProcessorCount"/> gives that). Falls back to it on another OS or a failed query.
    /// </summary>
    public static int LogicalCount => s_logicalCount;

    private static int QueryLogicalCount()
    {
        try
        {
            long count = 0;
            if (OperatingSystem.IsWindows())
                count = GetActiveProcessorCount(AllProcessorGroups);
            else if (OperatingSystem.IsLinux())
                count = sysconf(ScNprocessorsOnln);

            if (count > 0 && count <= int.MaxValue)
                return (int)count;
        }
        catch (Exception)
        {
            // An escaping exception would poison the type initializer; use the fallback.
        }

        return Environment.ProcessorCount;
    }

    [SupportedOSPlatform("windows")]
    [LibraryImport("kernel32")]
    private static partial uint GetActiveProcessorCount(ushort groupNumber);

    [SupportedOSPlatform("linux")]
    [LibraryImport("libc")]
    private static partial nint sysconf(int name);
}
