using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class BattleHistoryCurrentPlayer : GraphQuery
{
    public override string RequestHash => "8b59e806751e4e74359b416472925bb405601a626743084d2158af72cc3e7716";
}

public class BattleHistoryCurrentPlayerResponse : GraphQLResponse<BattleHistoryCurrentPlayerData>
{
}

public class BattleHistoryCurrentPlayerData
{
    [JsonPropertyName("currentPlayer")]
    public BattleCurrentPlayer CurrentPlayer { get; set; } = new();
}
