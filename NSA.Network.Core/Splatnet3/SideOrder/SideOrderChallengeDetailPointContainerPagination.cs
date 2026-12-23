using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.SideOrder;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderChallengeDetailPointContainerPagination : GraphQuery<SideOrderChallengeDetailPointContainerPaginationVariables>
{
    public override string RequestHash => "7f8793e70c0e145b84fd21d2ae776d0603f608d16a5cfb50aeaad024bdd835d1";

    public required override SideOrderChallengeDetailPointContainerPaginationVariables Variables { get; init; }
}

// The initial detail query fetches zero points; the app loads them in pages of ten.
public class SideOrderChallengeDetailPointContainerPaginationVariables : CursorPaginationVariables
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class SideOrderChallengeDetailPointContainerPaginationResponse : GraphQLResponse<SideOrderChallengeDetailPointContainerPaginationData>
{
}

public class SideOrderChallengeDetailPointContainerPaginationData
{
    [JsonPropertyName("node")]
    public SideOrderPointPage? Node { get; set; }
}

public class SideOrderPointPage : SideOrderTryReference
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("points")]
    public Connection<SideOrderTryPoint> Points { get; set; } = new();
}
