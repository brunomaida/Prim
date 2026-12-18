// Goldens: output of Wave 30597275 src/libs/Wave.Definitions/Identity/{Unid,UnidGenerator,UnidJsonConverter}.cs.
using System.Text.Json;
using FluentAssertions;
using Prim.Identity;
using Xunit;

namespace Prim.Tests.Identity;

public sealed class UnidJsonTests
{
    [Theory]
    [InlineData(0L, "\"0000000000000000\"")]
    [InlineData(1L, "\"0000000000000001\"")]
    [InlineData(0x0123456789ABCDEFL, "\"0123456789abcdef\"")]
    [InlineData(-1L, "\"ffffffffffffffff\"")]
    [InlineData(long.MinValue, "\"8000000000000000\"")]
    public void Unid_Json_MatchesWaveGolden_OnWrite(long raw, string expected)
    {
        JsonSerializer.Serialize(new Unid(raw)).Should().Be(expected);
    }

    [Theory]
    [InlineData("\"0123456789abcdef\"", 81985529216486895L)]
    [InlineData("\"0123456789ABCDEF\"", 81985529216486895L)]
    [InlineData("\"00000000-0000-0000-0000-000000000000\"", 3983162290893594069L)]
    [InlineData("\"3f2504e0-4f89-11d3-9a0c-0305e82c3301\"", -8455594537893603960L)]
    public void Unid_Json_MatchesWaveGolden_OnRead(string json, long expected)
    {
        JsonSerializer.Deserialize<Unid>(json).Raw.Should().Be(expected);
    }

    [Theory]
    [InlineData("\"\"")]
    [InlineData("\"not-an-id\"")]
    public void Unid_Json_InvalidString_ThrowsJsonException(string json)
    {
        var act = () => JsonSerializer.Deserialize<Unid>(json);

        act.Should().Throw<JsonException>();
    }

    [Theory]
    [InlineData("123")]
    [InlineData("true")]
    [InlineData("{}")]
    public void Unid_Json_NonStringToken_ThrowsJsonException(string json)
    {
        var act = () => JsonSerializer.Deserialize<Unid>(json);

        act.Should().Throw<JsonException>();
    }
}
