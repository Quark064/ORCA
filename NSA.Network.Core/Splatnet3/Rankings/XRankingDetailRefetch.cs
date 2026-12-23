using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class XRankingDetailRefetch : GraphQuery<XRankingDetailRefetchVariables>
{
    public override string RequestHash => "00e8e962cc65795c6480d10caddaee7e0262d5cdf81e5958ff8f3359bd2f9743";

    public required override XRankingDetailRefetchVariables Variables { get; init; }
}

public class XRankingDetailRefetchVariables
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("pageAr")]
    public int PageAr { get; set; } = 1;

    [JsonPropertyName("pageCl")]
    public int PageCl { get; set; } = 1;

    [JsonPropertyName("pageGl")]
    public int PageGl { get; set; } = 1;

    [JsonPropertyName("pageLf")]
    public int PageLf { get; set; } = 1;
}

public class XRankingDetailRefetchResponse : GraphQLResponse<XRankingDetailRefetchData>
{
}

public class XRankingDetailRefetchData
{
    [JsonPropertyName("xRanking")]
    public XRankingSeasonDetails? XRanking { get; set; }
}
