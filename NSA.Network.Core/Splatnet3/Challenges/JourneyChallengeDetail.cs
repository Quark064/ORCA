using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Challenges;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class JourneyChallengeDetail : GraphQuery<JourneyChallengeDetailVariables>
{
    public override string RequestHash => "ed634e52cd478ebc9d77d84831665aabfac14ac74bb343aa73c310539894169a";

    public required override JourneyChallengeDetailVariables Variables { get; init; }
}

public class JourneyChallengeDetailVariables
{
    [JsonPropertyName("journeyId")]
    public required string JourneyId { get; set; }
}

public class JourneyChallengeDetailResponse : GraphQLResponse<JourneyChallengeDetailData>
{
}

public class JourneyChallengeDetailData
{
    [JsonPropertyName("challengeHome")]
    public ChallengeProgress ChallengeHome { get; set; } = new();

    [JsonPropertyName("journey")]
    public JourneyChallenges? Journey { get; set; }
}
