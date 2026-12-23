using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class DetailFestVotingStatusRefetch : GraphQuery<DetailFestVotingStatusRefetchVariables>
{
    public override string RequestHash => "4a24f9ff7b1c5a5c520872ce083c1623354c3ec092a0bf95c0dc1c12a1e3fb63";

    public required override DetailFestVotingStatusRefetchVariables Variables { get; init; }
}

public class DetailFestVotingStatusRefetchVariables
{
    [JsonPropertyName("festId")]
    public required string FestId { get; set; }
}

public class DetailFestVotingStatusRefetchResponse : GraphQLResponse<DetailVotingStatusData>
{
}
