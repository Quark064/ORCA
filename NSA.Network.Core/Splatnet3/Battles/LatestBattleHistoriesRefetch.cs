using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class LatestBattleHistoriesRefetch : GraphQuery<LatestBattleHistoriesRefetchVariables>
{
    public override string RequestHash => "58bf17200ca97b55d37165d44902067b617d635e9c8e08e6721b97e9421a8b67";

    public override LatestBattleHistoriesRefetchVariables Variables { get; init; } = new();
}

public class LatestBattleHistoriesRefetchVariables : BattleHistoryRefetchVariables
{
}

public class LatestBattleHistoriesRefetchResponse : GraphQLResponse<LatestBattleHistoriesRefetchData>
{
}

public class LatestBattleHistoriesRefetchData
{
    [JsonPropertyName("currentFest")]
    public ActiveFest? CurrentFest { get; set; }

    [JsonPropertyName("latestBattleHistories")]
    public LatestBattleHistory LatestBattleHistories { get; set; } = new();

    [JsonPropertyName("currentPlayer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BattleCurrentPlayer? CurrentPlayer { get; set; }
}
