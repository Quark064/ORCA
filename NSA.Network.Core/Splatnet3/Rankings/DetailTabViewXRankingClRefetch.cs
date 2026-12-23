using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class DetailTabViewXRankingClRefetch : GraphQuery<DetailTabViewXRankingClRefetchVariables>
{
    public override string RequestHash => "485e5decc718feeccf6dffddfe572455198fdd373c639d68744ee81507df1a48";

    public required override DetailTabViewXRankingClRefetchVariables Variables { get; init; }
}

public class DetailTabViewXRankingClRefetchVariables : XRankingPageVariables
{
}

public class DetailTabViewXRankingClRefetchResponse : GraphQLResponse<DetailTabViewXRankingClRefetchData>
{
}

public class DetailTabViewXRankingClRefetchData
{
    [JsonPropertyName("node")]
    public XRankingClPage? Node { get; set; }
}

public class XRankingClPage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("xRankingCl")]
    public Connection<XRankingHolder> XRankingCl { get; set; } = new();
}
