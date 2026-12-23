using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class XRanking : GraphQuery<XRankingVariables>
{
    public override string RequestHash => "a5331ed228dbf2e904168efe166964e2be2b00460c578eee49fc0bc58b4b899c";

    public override XRankingVariables Variables { get; init; } = new();
}

public class XRankingVariables
{
    [JsonPropertyName("region")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public XRankingRegion? Region { get; set; }
}

public class XRankingResponse : GraphQLResponse<XRankingData>
{
}

public class XRankingData
{
    [JsonPropertyName("xRanking")]
    public XRankingBoard XRanking { get; set; } = new();
}
