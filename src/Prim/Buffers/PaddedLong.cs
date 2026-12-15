using System.Runtime.InteropServices;

namespace Prim.Buffers;

/// <summary>A <see cref="long"/> isolated on its own cache line pair: 64 B of padding before and after <see cref="Value"/>.</summary>
[StructLayout(LayoutKind.Explicit, Size = 128)]
public struct PaddedLong
{
    /// <summary>The padded value, at offset 64.</summary>
    [FieldOffset(64)] public long Value;
}
