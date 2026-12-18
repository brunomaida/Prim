using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Prim.Text;

/// <summary>
/// Blittable fixed-capacity UTF-16 string with inline storage of exactly 16 chars (32 bytes).
/// </summary>
/// <remarks>
/// Backed by <see cref="InlineArrayAttribute"/>, the struct contains 16 consecutive <see cref="char"/> slots
/// and no separate length field — length is derived from the first <c>\0</c> terminator.
/// Write operations truncate silently if the source exceeds <see cref="Capacity"/>;
/// callers can detect truncation by comparing the returned written-count to the source length.
/// Designed for wire payloads and hot-path lookups where heap allocation is forbidden.
/// The tail after the first <c>\0</c> must be zero; <see cref="Write"/> guarantees it only for sources without an embedded <c>\0</c>.
/// </remarks>
[InlineArray(Capacity)]
public struct FixedString16 : IEquatable<FixedString16>
{
    /// <summary>Maximum number of <see cref="char"/> elements that can be stored inline.</summary>
    public const int Capacity = 16;

    private char _element0;

    /// <summary>
    /// Number of significant characters currently stored (0..<see cref="Capacity"/>).
    /// Counted by scanning until the first <c>\0</c> or <see cref="Capacity"/>, whichever comes first.
    /// </summary>
    public readonly int Length
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get
        {
            ReadOnlySpan<char> span = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in _element0), Capacity);
            int idx = span.IndexOf('\0');
            return idx < 0 ? Capacity : idx;
        }
    }

    /// <summary>
    /// Returns a read-only span over the significant characters (0..<see cref="Length"/>).
    /// </summary>
    /// <remarks>The span aliases this instance and must not outlive it.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [UnscopedRef]
    public readonly ReadOnlySpan<char> AsSpan()
    {
        ReadOnlySpan<char> span = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in _element0), Capacity);
        int idx = span.IndexOf('\0');
        return idx < 0 ? span : span.Slice(0, idx);
    }

    /// <summary>
    /// Writes up to <see cref="Capacity"/> characters from <paramref name="source"/> into the buffer,
    /// truncating silently if the source is longer. Tail beyond the copied region is zero-filled
    /// so stale characters from previous writes are erased.
    /// </summary>
    /// <param name="source">Characters to copy.</param>
    /// <returns>The number of characters actually written.</returns>
    public int Write(ReadOnlySpan<char> source)
    {
        Span<char> span = MemoryMarshal.CreateSpan(ref _element0, Capacity);
        int toCopy = source.Length < Capacity ? source.Length : Capacity;
        source.Slice(0, toCopy).CopyTo(span);
        if (toCopy < Capacity)
        {
            span.Slice(toCopy).Clear();
        }
        return toCopy;
    }

    /// <summary>
    /// Allocates a <see cref="string"/> containing the significant characters.
    /// Intended for cold-path use (logging, display) only.
    /// </summary>
    public readonly override string ToString() => new string(AsSpan()); // [cold-path]

    /// <inheritdoc/>
    /// <remarks>Compares all chars: the tail after the first <c>\0</c> must be zero, and <see cref="Write"/> guarantees it only for sources without an embedded <c>\0</c>.</remarks>
    public readonly bool Equals(FixedString16 other)
    {
        ReadOnlySpan<char> a = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in _element0), Capacity);
        ReadOnlySpan<char> b = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.AsRef(in other._element0), Capacity);
        return a.SequenceEqual(b);
    }

    /// <inheritdoc/>
    public readonly override bool Equals(object? obj) => obj is FixedString16 other && Equals(other);

    /// <inheritdoc/>
    public readonly override int GetHashCode()
    {
        ReadOnlySpan<char> span = AsSpan();
        var hash = new HashCode();
        hash.AddBytes(MemoryMarshal.AsBytes(span));
        return hash.ToHashCode();
    }

    public static bool operator ==(FixedString16 left, FixedString16 right) => left.Equals(right);
    public static bool operator !=(FixedString16 left, FixedString16 right) => !left.Equals(right);
}
