using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Rankings;

public class XRankingPageVariables
{
    [JsonPropertyName("cursor")]
    public required string Cursor { get; set; }

    [JsonPropertyName("first")]
    public int First { get; set; } = 25;

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("page")]
    public int Page { get; set; } = 1;
}
