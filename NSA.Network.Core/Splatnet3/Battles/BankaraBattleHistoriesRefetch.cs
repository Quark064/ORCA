using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class BankaraBattleHistoriesRefetch : GraphQuery<BankaraBattleHistoriesRefetchVariables>
{
    public override string RequestHash => "7673fe37d5d5d81fa37d0b1cc02cffd7453a809ecc76b000c67d61aa51a39890";

    public override BankaraBattleHistoriesRefetchVariables Variables { get; init; } = new();
}

public class BankaraBattleHistoriesRefetchVariables : BattleHistoryRefetchVariables
{
}

public class BankaraBattleHistoriesRefetchResponse : GraphQLResponse<BankaraBattleHistoriesRefetchData>
{
}

public class BankaraBattleHistoriesRefetchData
{
    [JsonPropertyName("bankaraBattleHistories")]
    public BankaraBattleHistory BankaraBattleHistories { get; set; } = new();

    [JsonPropertyName("currentPlayer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BattleCurrentPlayer? CurrentPlayer { get; set; }
}
