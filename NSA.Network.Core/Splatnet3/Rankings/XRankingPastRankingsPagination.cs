using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class XRankingPastRankingsPagination : GraphQuery<XRankingPastRankingsPaginationVariables>
{
    public override string RequestHash => "8acd733f8a76bfc1f6ba5204cb67c64d840ec3a03e4b1bcdace02f8e2c79a8de";

    public required override XRankingPastRankingsPaginationVariables Variables { get; init; }
}

public class XRankingPastRankingsPaginationVariables : CursorPaginationVariables
{
    [JsonPropertyName("region")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public XRankingRegion? Region { get; set; }
}

public class XRankingPastRankingsPaginationResponse : GraphQLResponse<XRankingPastRankingsPaginationData>
{
}

public class XRankingPastRankingsPaginationData
{
    [JsonPropertyName("xRanking")]
    public XRankingPastSeasons XRanking { get; set; } = new();
}
