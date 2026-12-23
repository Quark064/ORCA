using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Challenges;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class Journey : GraphQuery<JourneyVariables>
{
    public override string RequestHash => "c0cd04d2f0b00444853bae0d7e7f1ac534dfd7ff593c738ab9ba4456b1e85f8a";

    public required override JourneyVariables Variables { get; init; }
}

public class JourneyVariables
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class JourneyResponse : GraphQLResponse<JourneyData>
{
}

public class JourneyData
{
    [JsonPropertyName("challengeInfo")]
    public ChallengeProgress ChallengeInfo { get; set; } = new();

    [JsonPropertyName("journey")]
    public ChallengeJourney? Journey { get; set; }
}
