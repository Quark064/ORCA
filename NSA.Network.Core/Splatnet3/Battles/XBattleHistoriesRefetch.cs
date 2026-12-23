using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class XBattleHistoriesRefetch : GraphQuery<XBattleHistoriesRefetchVariables>
{
    public override string RequestHash => "a175dc519f551c0bbeed04286194dc12b1a05e3117ab73f6743e5799e91f903a";

    public override XBattleHistoriesRefetchVariables Variables { get; init; } = new();
}

public class XBattleHistoriesRefetchVariables : BattleHistoryRefetchVariables
{
}

public class XBattleHistoriesRefetchResponse : GraphQLResponse<XBattleHistoriesRefetchData>
{
}

public class XBattleHistoriesRefetchData
{
    [JsonPropertyName("xBattleHistories")]
    public XBattleHistory XBattleHistories { get; set; } = new();

    [JsonPropertyName("currentPlayer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BattleCurrentPlayer? CurrentPlayer { get; set; }
}
