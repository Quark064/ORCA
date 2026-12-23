using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class LatestBattleHistories : GraphQuery
{
    public override string RequestHash => "b24d22fd6cb251c515c2b90044039698aa27bc1fab15801d83014d919cd45780";
}

public class LatestBattleHistoriesResponse : GraphQLResponse<LatestBattleHistoriesData>
{
}

public class LatestBattleHistoriesData
{
    [JsonPropertyName("currentFest")]
    public ActiveFest? CurrentFest { get; set; }

    [JsonPropertyName("latestBattleHistories")]
    public LatestBattleHistory LatestBattleHistories { get; set; } = new();
}
