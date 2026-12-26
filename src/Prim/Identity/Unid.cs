using System;
using System.Runtime.InteropServices;
using System.Text.Json.Serialization;
using Prim.Time;

namespace Prim.Identity;

/// <summary>
/// 8-byte domain identifier. Time-ordered (sortable), fast-equals, zero-allocation JSON serialization.
/// Replaces <see cref="System.Guid"/> (16 bytes) for all domain entity identifiers on hot and warm paths.
/// </summary>
/// <remarks>
/// Layout: [42b unix-ms timestamp | 22b counter]. The counter is shared by the whole process and is not reset
/// each millisecond; it starts at a random 16-bit offset and wraps every 4,194,304 increments.
/// Identifiers are unique within one process only, under the conditions on <see cref="NewId"/>;
/// there is no cross-process guarantee.
/// </remarks>
[StructLayout(LayoutKind.Sequential, Size = 8)]
[JsonConverter(typeof(UnidJsonConverter))]
public readonly struct Unid : IEquatable<Unid>, IComparable<Unid>, IFormattable
{
    private readonly long _value;

    /// <summary>The zero/default instance. Sentinel for "no identifier assigned".</summary>
    public static readonly Unid Empty = default;

    /// <summary>Constructs an <see cref="Unid"/> from a raw 64-bit value.</summary>
    /// <param name="value">Raw 64-bit value, as returned by <see cref="Raw"/>.</param>
    public Unid(long value) => _value = value;

    /// <summary>Raw 64-bit backing value. Use for IPC wire encode via <c>Unsafe.WriteUnaligned</c>.</summary>
    public long Raw => _value;

    /// <summary><see langword="true"/> when this instance holds the zero value (default/unassigned).</summary>
    public bool IsEmpty => _value == 0;

    /// <summary>Creates an identifier from the clock's millisecond and the process-wide counter.</summary>
    /// <param name="clock">Source of the millisecond timestamp.</param>
    /// <remarks>
    /// Unique only while the clock never steps back and advances at least 1 ms every 4,000,000 calls process-wide;
    /// a frozen clock repeats identifiers. When the counter crosses a multiple of 65,536 during the call, the call reads
    /// the clock again; it returns once a clock read finishes without such a crossing. Ordered by millisecond; within one
    /// millisecond, one thread's calls stay ordered except where the counter wraps.
    /// A clock below 1 ms (<c>UtcNanos &lt; 1_000_000</c>) can yield <see cref="Empty"/>.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="clock"/> is <see langword="null"/>.</exception>
    public static Unid NewId(IClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        return new(UnidGenerator.Next(clock));
    }

    /// <summary>
    /// Derives a deterministic <see cref="Unid"/> from a legacy <see cref="System.Guid"/> via SHA-256.
    /// Used for backward-compatible migration of files that stored <c>System.Guid</c> IDs.
    /// Takes the first 8 bytes of SHA-256(<paramref name="guid"/>.ToByteArray()) interpreted as big-endian Int64.
    /// </summary>
    /// <param name="guid">Source GUID to hash.</param>
    public static Unid FromGuidHash(Guid guid)
    {
        Span<byte> guidBytes = stackalloc byte[16];
        Span<byte> hashBytes = stackalloc byte[32];
        _ = guid.TryWriteBytes(guidBytes);
        System.Security.Cryptography.SHA256.HashData(guidBytes, hashBytes);
        long value = System.Buffers.Binary.BinaryPrimitives.ReadInt64BigEndian(hashBytes);
        return new Unid(value == 0 ? 1L : value);
    }

    /// <summary>
    /// Parses a 16-character lowercase hexadecimal string into an <see cref="Unid"/>.
    /// </summary>
    /// <param name="hex">Exactly 16 hex characters (lowercase or uppercase).</param>
    /// <returns>Parsed identifier.</returns>
    /// <exception cref="FormatException">Thrown when <paramref name="hex"/> is not a valid 16-char hex string.</exception>
    public static Unid Parse(ReadOnlySpan<char> hex)
    {
        if (!TryParse(hex, out var id))
            throw new FormatException($"Unid.Parse: expected 16 hex characters, got '{hex.ToString()}'."); // [cold-path]
        return id;
    }

    /// <summary>
    /// Tries to parse a 16-character hexadecimal string into an <see cref="Unid"/>.
    /// </summary>
    /// <param name="hex">Input span — must be exactly 16 characters.</param>
    /// <param name="id">Parsed value on success; <see cref="Empty"/> on failure.</param>
    /// <returns><see langword="true"/> on success.</returns>
    public static bool TryParse(ReadOnlySpan<char> hex, out Unid id)
    {
        id = default;
        if (hex.Length != 16) return false;

        long value = 0;
        for (int i = 0; i < 16; i++)
        {
            int nibble = HexNibble(hex[i]);
            if (nibble < 0) return false;
            value = (value << 4) | (uint)nibble;
        }
        id = new Unid(value);
        return true;
    }

    /// <summary>
    /// Formats the identifier as a 16-character lowercase hex string (e.g., <c>"0a1b2c3d4e5f6789"</c>).
    /// </summary>
    public override string ToString() => _value.ToString("x16"); // [cold-path]

    /// <inheritdoc/>
    public string ToString(string? format, IFormatProvider? fp) => format switch
    {
        null or "x16" or "x" => _value.ToString("x16"), // [cold-path]
        "X16" or "X"         => _value.ToString("X16"), // [cold-path]
        _                    => throw new FormatException($"Unid: unsupported format '{format}'. Supported: null, \"x16\", \"X16\".") // [cold-path]
    };

    /// <inheritdoc/>
    public bool Equals(Unid other) => _value == other._value;

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is Unid other && Equals(other);

    /// <inheritdoc/>
    public override int GetHashCode() => _value.GetHashCode();

    /// <inheritdoc/>
    public int CompareTo(Unid other)
    {
        ulong a = (ulong)_value;
        ulong b = (ulong)other._value;
        return a < b ? -1 : a > b ? 1 : 0;
    }

    /// <summary>Equality operator — compares raw backing values.</summary>
    public static bool operator ==(Unid a, Unid b) => a._value == b._value;

    /// <summary>Inequality operator.</summary>
    public static bool operator !=(Unid a, Unid b) => a._value != b._value;

    // ── helpers ──────────────────────────────────────────────────────────────

    private static int HexNibble(char c) => c switch
    {
        >= '0' and <= '9' => c - '0',
        >= 'a' and <= 'f' => c - 'a' + 10,
        >= 'A' and <= 'F' => c - 'A' + 10,
        _                  => -1
    };
}
