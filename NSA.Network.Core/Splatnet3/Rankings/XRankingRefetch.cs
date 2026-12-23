using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class XRankingRefetch : GraphQuery<XRankingRefetchVariables>
{
    public override string RequestHash => "ed0bc98b9c8925dac7b43c19b175e9d9a5c0c86dfc21ac798ecf9e1e1afa7da3";

    public override XRankingRefetchVariables Variables { get; init; } = new();
}

public class XRankingRefetchVariables
{
    [JsonPropertyName("region")]
    public XRankingRegion? Region { get; set; }
}

public class XRankingRefetchResponse : GraphQLResponse<XRankingData>
{
}
