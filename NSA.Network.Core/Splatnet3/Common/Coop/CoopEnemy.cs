using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Coop;

public class CoopBossSummary
{
    [JsonPropertyName("boss")]
    public CoopEnemySummary Boss { get; set; } = new();

    [JsonPropertyName("hasDefeatBoss")]
    public bool HasDefeatBoss { get; set; }
}

public class CoopEnemySummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
