using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Prim.Identity;

/// <summary>
/// JSON converter for <see cref="Unid"/>. Serializes as a 16-character lowercase hex string.
/// Compatible with <see cref="System.Text.Json"/>'s source-gen and reflection modes.
/// </summary>
public sealed class UnidJsonConverter : JsonConverter<Unid>
{
    /// <inheritdoc/>
    public override Unid Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException($"Expected string token for Unid, got {reader.TokenType}."); // [cold-path]

        // GetString() allocates; acceptable on cold path (JSON deserialization).
        var s = reader.GetString(); // [cold-path]
        if (s is null)
            throw new JsonException("Invalid Unid value: null.");

        // Fast path: 16-char hex — the native format.
        if (Unid.TryParse(s.AsSpan(), out var id))
            return id;

        // Backward-compat: legacy files stored System.Guid (36-char dashed format).
        if (Guid.TryParse(s, out var guid))
            return Unid.FromGuidHash(guid);

        throw new JsonException($"Invalid Unid value: '{s}'."); // [cold-path]
    }

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Unid value, JsonSerializerOptions options)
    {
        // Write 16-char hex string directly — no intermediate string allocation.
        Span<char> buf = stackalloc char[16];
        long raw = value.Raw;
        for (int i = 15; i >= 0; i--)
        {
            buf[i] = NibbleToHex((int)(raw & 0xF));
            raw >>= 4;
        }
        writer.WriteStringValue(buf);
    }

    private static char NibbleToHex(int n) => (char)(n < 10 ? '0' + n : 'a' + n - 10);
}
