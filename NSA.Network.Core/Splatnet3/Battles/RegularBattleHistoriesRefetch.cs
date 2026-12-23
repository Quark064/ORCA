using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class RegularBattleHistoriesRefetch : GraphQuery<RegularBattleHistoriesRefetchVariables>
{
    public override string RequestHash => "e818519b50e877ac6aeaeaf19e0695356f28002ad4ccf77c1c4867ef0df9a6d7";

    public override RegularBattleHistoriesRefetchVariables Variables { get; init; } = new();
}

public class RegularBattleHistoriesRefetchVariables : BattleHistoryRefetchVariables
{
}

public class RegularBattleHistoriesRefetchResponse : GraphQLResponse<RegularBattleHistoriesRefetchData>
{
}

public class RegularBattleHistoriesRefetchData
{
    [JsonPropertyName("regularBattleHistories")]
    public RegularBattleHistory RegularBattleHistories { get; set; } = new();

    [JsonPropertyName("currentPlayer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BattleCurrentPlayer? CurrentPlayer { get; set; }
}
