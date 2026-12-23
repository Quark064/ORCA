using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Battles;

public class BattleHistoryRefetchVariables
{
    [JsonPropertyName("fetchCurrentPlayer")]
    public bool FetchCurrentPlayer { get; set; } = true;
}
