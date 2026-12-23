using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class PrivateBattleHistoriesRefetch : GraphQuery<PrivateBattleHistoriesRefetchVariables>
{
    public override string RequestHash => "3dd1b491b2b563e9dfc613e01f0b8e977e122d901bc17466743a82b7c0e6c33a";

    public override PrivateBattleHistoriesRefetchVariables Variables { get; init; } = new();
}

public class PrivateBattleHistoriesRefetchVariables : BattleHistoryRefetchVariables
{
}

public class PrivateBattleHistoriesRefetchResponse : GraphQLResponse<PrivateBattleHistoriesRefetchData>
{
}

public class PrivateBattleHistoriesRefetchData
{
    [JsonPropertyName("privateBattleHistories")]
    public PrivateBattleHistory PrivateBattleHistories { get; set; } = new();

    [JsonPropertyName("currentPlayer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BattleCurrentPlayer? CurrentPlayer { get; set; }
}
