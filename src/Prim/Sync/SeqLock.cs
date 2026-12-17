using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
#if !NET10_0_OR_GREATER
using System.Runtime.Intrinsics.X86;
#endif

namespace Prim.Sync;

/// <summary>
/// Sequence lock for one writer and many readers; the sequence sits alone at offset 64 of a 128 B block.
/// Readers retry: <c>s = BeginRead()</c>, copy the protected data, then accept the copy only if <c>TryEndRead(s)</c>.
/// Never copy a <see cref="SeqLock"/> and never store it in a <see langword="readonly"/> field: a defensive copy
/// makes <see cref="TryEndRead"/> always succeed, so torn reads validate. Pass it only by ref.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 128)]
public struct SeqLock
{
    [FieldOffset(64)] private long _sequence; // even = stable, odd = write in progress

    /// <summary>Starts a write: makes the sequence odd. Single writer only.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void BeginWrite()
    {
        long s = _sequence;
        Volatile.Write(ref _sequence, s + 1);
        Thread.MemoryBarrier();
    }

    /// <summary>Ends a write: makes the sequence even again, after every protected store.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void EndWrite()
    {
        Thread.MemoryBarrier();
        Volatile.Write(ref _sequence, _sequence + 1);
    }

    /// <summary>Returns the current even sequence, waiting while a write is in progress. No full fence.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public long BeginRead()
    {
        long s = Volatile.Read(ref _sequence);
        while ((s & 1) != 0)
        {
            Thread.SpinWait(4);
            s = Volatile.Read(ref _sequence);
        }
        return s;
    }

    /// <summary>
    /// Returns <see langword="true"/> if no write overlapped the read that began with <paramref name="sequence"/>.
    /// On net10, and on net9 off x86/x64, a read barrier keeps the caller's plain data loads above the second
    /// sequence load. On net9 x64 the order relies on current RyuJIT behaviour; verified only at PrimSeqLockReadDisasm.Read.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryEndRead(long sequence)
    {
#if NET10_0_OR_GREATER
        Volatile.ReadBarrier();
#else
        // x64/x86: TSO keeps load order; plain-load order relies on current RyuJIT, verified only at PrimSeqLockReadDisasm.Read.
        if (!X86Base.IsSupported) Thread.MemoryBarrier();
#endif
        return Volatile.Read(ref _sequence) == sequence;
    }
}
