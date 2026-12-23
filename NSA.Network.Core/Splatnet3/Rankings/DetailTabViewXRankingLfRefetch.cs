using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class DetailTabViewXRankingLfRefetch : GraphQuery<DetailTabViewXRankingLfRefetchVariables>
{
    public override string RequestHash => "ca55206629f2c9fab38d74e49dda3c5452a83dd02a5a7612a2520a1fc77ae228";

    public required override DetailTabViewXRankingLfRefetchVariables Variables { get; init; }
}

public class DetailTabViewXRankingLfRefetchVariables : XRankingPageVariables
{
}

public class DetailTabViewXRankingLfRefetchResponse : GraphQLResponse<DetailTabViewXRankingLfRefetchData>
{
}

public class DetailTabViewXRankingLfRefetchData
{
    [JsonPropertyName("node")]
    public XRankingLfPage? Node { get; set; }
}

public class XRankingLfPage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("xRankingLf")]
    public Connection<XRankingHolder> XRankingLf { get; set; } = new();
}
