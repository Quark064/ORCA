using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class JourneyChallengeDetailRefetch : GraphQuery<JourneyChallengeDetailRefetchVariables>
{
    public override string RequestHash => "c7e4044cc4320e4ae44ccda1b7eb74897d213628c4e5d2f2863df5f8e8a9478d";

    public required override JourneyChallengeDetailRefetchVariables Variables { get; init; }
}

public class JourneyChallengeDetailRefetchVariables
{
    [JsonPropertyName("journeyId")]
    public required string JourneyId { get; set; }
}

public class JourneyChallengeDetailRefetchResponse : GraphQLResponse<JourneyChallengeDetailData>
{
}
