using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopPagerLatestCoop : GraphQuery
{
    public override string RequestHash => "87eeb5d0206a5af6046ab9f24348cfc86d831fd5089e6c0a2d1fde436f056202";
}

public class CoopPagerLatestCoopResponse : GraphQLResponse<CoopPagerLatestCoopData>
{
}

public class CoopPagerLatestCoopData
{
    [JsonPropertyName("coopResult")]
    public LatestCoopResult CoopResult { get; set; } = new();
}

public class LatestCoopResult : CoopResultSummary
{
    [JsonPropertyName("historyGroupsOnlyFirst")]
    public NodeList<LatestCoopHistoryGroup> HistoryGroupsOnlyFirst { get; set; } = new();
}

public class LatestCoopHistoryGroup
{
    [JsonPropertyName("historyDetails")]
    public NodeList<CoopMatchReference> HistoryDetails { get; set; } = new();
}
