using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopPagerLatestCoop : GraphQuery
{
    public override string RequestHash => "bc8a3d48e91d5d695ef52d52ae466920670d4f4381cb288cd570dc8160250457";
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
