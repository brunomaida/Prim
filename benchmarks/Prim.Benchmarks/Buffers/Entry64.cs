using System.Runtime.InteropServices;

namespace Prim.Benchmarks.Buffers;

/// <summary>64-byte cache-line-sized payload. Same layout as Relay v1.2.0 <c>Relay.Benchmarks.Entry64</c>.</summary>
[StructLayout(LayoutKind.Sequential, Size = 64)]
public struct Entry64
{
    /// <summary>First 8-byte payload word.</summary>
    public long A;
    /// <summary>Second 8-byte payload word.</summary>
    public long B;
}
