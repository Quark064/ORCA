using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class XRankingRefetch : GraphQuery<XRankingRefetchVariables>
{
    public override string RequestHash => "5a469004feb402a1d44a10820b647def2d4eb320436f6add4431194a34d0b497";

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
