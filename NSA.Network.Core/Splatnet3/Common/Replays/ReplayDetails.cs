using NSA.Network.Core.Splatnet3.Common.Battles;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Replays;

public class ReplayDetails
{
    [JsonPropertyName("historyDetail")]
    public ReplayBattle HistoryDetail { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("replayCode")]
    public string ReplayCode { get; set; } = string.Empty;
}
