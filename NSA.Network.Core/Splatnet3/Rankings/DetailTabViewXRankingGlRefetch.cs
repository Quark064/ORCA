using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class DetailTabViewXRankingGlRefetch : GraphQuery<DetailTabViewXRankingGlRefetchVariables>
{
    public override string RequestHash => "6ab0299d827378d2cae1e608d349168cd4db21dd11164c542d405ed689c9f622";

    public required override DetailTabViewXRankingGlRefetchVariables Variables { get; init; }
}

public class DetailTabViewXRankingGlRefetchVariables : XRankingPageVariables
{
}

public class DetailTabViewXRankingGlRefetchResponse : GraphQLResponse<DetailTabViewXRankingGlRefetchData>
{
}

public class DetailTabViewXRankingGlRefetchData
{
    [JsonPropertyName("node")]
    public XRankingGlPage? Node { get; set; }
}

public class XRankingGlPage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("xRankingGl")]
    public Connection<XRankingHolder> XRankingGl { get; set; } = new();
}
