using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.SideOrder;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderChallengeDetail : GraphQuery<SideOrderChallengeDetailVariables>
{
    public override string RequestHash => "79c6ed209d1725f701cf76a719e581be5f6cff76128d4f47993f85384c874393";

    public required override SideOrderChallengeDetailVariables Variables { get; init; }
}

public class SideOrderChallengeDetailVariables
{
    [JsonPropertyName("tryResultId")]
    public required string TryResultId { get; set; }
}

public class SideOrderChallengeDetailResponse : GraphQLResponse<SideOrderChallengeDetailData>
{
}

public class SideOrderChallengeDetailData
{
    [JsonPropertyName("node")]
    public SideOrderTryDetail? Node { get; set; }
}
