using System;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Threading;

namespace Prim.Buffers;

/// <summary>
/// The only <see cref="NativeMemory"/> call site in Prim (A4). Every allocation takes a single byte count,
/// so the <c>(elementCount, elementSize)</c> overload cannot be hit by a swapped argument.
/// </summary>
/// <remarks>
/// Known limitation (same as Relay 1.2.0): the <c>VirtualLock</c> taken by <c>PreFaultAndLock</c> is never
/// unlocked on <see cref="FreeAligned"/>. Unlock-on-free is deferred to 0.2.
/// </remarks>
public static unsafe partial class NativeBuffer
{
    private const nuint MaxAlignment = 4096;
    private const nuint PageSize = 4096;

    /// <summary>Bytes outstanding via <see cref="AllocZeroedAligned"/> on this thread. Footprint tests only; reconciles for same-thread alloc and free.</summary>
    [ThreadStatic] public static long BytesOutstanding;

    /// <summary>Allocates <paramref name="bytes"/> zeroed bytes aligned to <paramref name="alignment"/>. Free only via <see cref="FreeAligned"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="bytes"/> is 0, or <paramref name="alignment"/> is not a power of two or exceeds 4096.</exception>
    public static void* AllocZeroedAligned(nuint bytes, nuint alignment = 64)
    {
        if (bytes == 0)
            throw new ArgumentOutOfRangeException(nameof(bytes), "Byte count must be positive.");
        if (!BitOperations.IsPow2(alignment) || alignment > MaxAlignment)
            throw new ArgumentOutOfRangeException(nameof(alignment), "Alignment must be a power of two no greater than 4096.");

        void* p = NativeMemory.AlignedAlloc(bytes, alignment);
        NativeMemory.Clear(p, bytes);
        BytesOutstanding += (long)bytes;
        return p;
    }

    /// <summary>Frees a block from <see cref="AllocZeroedAligned"/>. <paramref name="bytes"/> must equal the allocated size. A null <paramref name="p"/> is a no-op.</summary>
    public static void FreeAligned(void* p, nuint bytes)
    {
        if (p == null) return;

        NativeMemory.AlignedFree(p);
        BytesOutstanding -= (long)bytes;
    }

    /// <summary>Zeroes owned memory. Not an allocation: <see cref="BytesOutstanding"/> is unchanged.</summary>
    internal static void Clear(void* p, nuint bytes) => NativeMemory.Clear(p, bytes);

    /// <summary>Touches every 4 KiB page and the last byte, then tries <c>VirtualLock</c> on Windows (failure ignored).</summary>
    internal static void PreFaultAndLock(void* p, nuint bytes)
    {
        if (bytes == 0) return;

        byte* b = (byte*)p;
        for (nuint i = 0; i < bytes; i += PageSize)
            Volatile.Read(ref b[i]);

        Volatile.Read(ref b[bytes - 1]);

        if (OperatingSystem.IsWindows())
            TryVirtualLock(p, bytes);
    }

    [SupportedOSPlatform("windows")]
    private static void TryVirtualLock(void* p, nuint bytes) => VirtualLock(p, bytes);

    [LibraryImport("kernel32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static partial bool VirtualLock(void* lpAddress, nuint dwSize);
}
