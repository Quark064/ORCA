using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class DetailVotingStatus : GraphQuery<DetailVotingStatusVariables>
{
    public override string RequestHash => "e2aafab18dab26ba1b6d40838c6842201f6480d62f8f3dffecad8dd4c5b102c1";

    public required override DetailVotingStatusVariables Variables { get; init; }
}

public class DetailVotingStatusVariables
{
    [JsonPropertyName("festId")]
    public required string FestId { get; set; }
}

public class DetailVotingStatusResponse : GraphQLResponse<DetailVotingStatusData>
{
}

public class DetailVotingStatusData
{
    [JsonPropertyName("fest")]
    public FestVotingStatus? Fest { get; set; }
}
