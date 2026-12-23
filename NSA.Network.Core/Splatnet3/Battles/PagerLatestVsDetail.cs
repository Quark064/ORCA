using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class PagerLatestVsDetail : GraphQuery
{
    public override string RequestHash => "73462e18d464acfdf7ac36bde08a1859aa2872a90ed0baed69c94864c20de046";
}

public class PagerLatestVsDetailResponse : GraphQLResponse<PagerLatestVsDetailData>
{
}

public class PagerLatestVsDetailData
{
    [JsonPropertyName("vsResult")]
    public LatestBattlePageResult VsResult { get; set; } = new();
}

public class LatestBattlePageResult
{
    [JsonPropertyName("historyGroups")]
    public NodeList<LatestBattlePage> HistoryGroups { get; set; } = new();
}

public class LatestBattlePage
{
    [JsonPropertyName("historyDetails")]
    public NodeList<LatestBattleReference> HistoryDetails { get; set; } = new();
}

public class LatestBattleReference : BattleReference
{
    [JsonPropertyName("vsMode")]
    public VsModeSummary VsMode { get; set; } = new();
}
