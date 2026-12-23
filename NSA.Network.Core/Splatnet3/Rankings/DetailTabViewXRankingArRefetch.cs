using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class DetailTabViewXRankingArRefetch : GraphQuery<DetailTabViewXRankingArRefetchVariables>
{
    public override string RequestHash => "0dc7b908c6d7ad925157a7fa60915523dab4613e6902f8b3359ae96be1ba175f";

    public required override DetailTabViewXRankingArRefetchVariables Variables { get; init; }
}

public class DetailTabViewXRankingArRefetchVariables : XRankingPageVariables
{
}

public class DetailTabViewXRankingArRefetchResponse : GraphQLResponse<DetailTabViewXRankingArRefetchData>
{
}

public class DetailTabViewXRankingArRefetchData
{
    [JsonPropertyName("node")]
    public XRankingArPage? Node { get; set; }
}

public class XRankingArPage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("xRankingAr")]
    public Connection<XRankingHolder> XRankingAr { get; set; } = new();
}
