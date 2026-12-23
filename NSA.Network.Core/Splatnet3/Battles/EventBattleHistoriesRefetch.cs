using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class EventBattleHistoriesRefetch : GraphQuery<EventBattleHistoriesRefetchVariables>
{
    public override string RequestHash => "a30281d08421b916902e4972f0d48d4d3346a92a68cbadcdb58b4e1a06273296";

    public override EventBattleHistoriesRefetchVariables Variables { get; init; } = new();
}

public class EventBattleHistoriesRefetchVariables : BattleHistoryRefetchVariables
{
}

public class EventBattleHistoriesRefetchResponse : GraphQLResponse<EventBattleHistoriesRefetchData>
{
}

public class EventBattleHistoriesRefetchData
{
    [JsonPropertyName("eventBattleHistories")]
    public EventBattleHistory EventBattleHistories { get; set; } = new();

    [JsonPropertyName("currentPlayer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BattleCurrentPlayer? CurrentPlayer { get; set; }
}
