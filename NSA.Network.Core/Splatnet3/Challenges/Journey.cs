using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Challenges;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class Journey : GraphQuery<JourneyVariables>
{
    public override string RequestHash => "654ab98ebbb2057cb3e5d2c492cf03fd1acfba264108435f50b26295646db8ec";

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
    public ChallengeInfo ChallengeInfo { get; set; } = new();

    [JsonPropertyName("journey")]
    public ChallengeJourney? Journey { get; set; }
}
