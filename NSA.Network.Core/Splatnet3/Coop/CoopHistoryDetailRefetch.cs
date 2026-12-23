using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopHistoryDetailRefetch : GraphQuery<CoopHistoryDetailRefetchVariables>
{
    public override string RequestHash => "4bf516ccfd9a3f4efc32b215c59ae42c2a06dd2d8f73de95c2676dea6db74446";

    public required override CoopHistoryDetailRefetchVariables Variables { get; init; }
}

public class CoopHistoryDetailRefetchVariables
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class CoopHistoryDetailRefetchResponse : GraphQLResponse<CoopHistoryDetailRefetchData>
{
}

public class CoopHistoryDetailRefetchData
{
    [JsonPropertyName("node")]
    public CoopMatchPager? Node { get; set; }
}
