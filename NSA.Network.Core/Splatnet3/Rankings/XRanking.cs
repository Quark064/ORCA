using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class XRanking : GraphQuery<XRankingVariables>
{
    public override string RequestHash => "b5b2b330269dc29181fc55e297cd759a36fc02270c879fab6362c3084fff78b2";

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
