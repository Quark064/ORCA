using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Rankings;

public class WeaponTopsPageVariables
{
    [JsonPropertyName("cursor")]
    public required string Cursor { get; set; }

    [JsonPropertyName("first")]
    public int First { get; set; } = 25;

    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class XRankingPageVariables : WeaponTopsPageVariables
{
    [JsonPropertyName("page")]
    public int Page { get; set; } = 1;
}
