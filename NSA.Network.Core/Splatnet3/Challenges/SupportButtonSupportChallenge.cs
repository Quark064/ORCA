using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Challenges;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class SupportButtonSupportChallenge : GraphQuery<SupportButtonSupportChallengeVariables>
{
    public override string RequestHash => "3165b76878d09ea55a7194e675397a5e030a2a89b98a0e81af77e346c625c4fd";

    public required override SupportButtonSupportChallengeVariables Variables { get; init; }
}

public class SupportButtonSupportChallengeVariables
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class SupportButtonSupportChallengeResponse : GraphQLResponse<SupportButtonSupportChallengeData>
{
}

public class SupportButtonSupportChallengeData
{
    [JsonPropertyName("supportChallenge")]
    public SupportChallengePayload SupportChallenge { get; set; } = new();
}

public class SupportedJourney
{
    [JsonPropertyName("gratitude")]
    public string? Gratitude { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("state")]
    public ChallengeState State { get; set; }

    [JsonPropertyName("supportedCount")]
    public int SupportedCount { get; set; }
}

public class NextJourney
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("state")]
    public ChallengeState State { get; set; }
}

public class UserErrorMessage
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

public class SupportChallengePayload
{
    [JsonPropertyName("afterPaintPoint")]
    public int AfterPaintPoint { get; set; }

    [JsonPropertyName("challenge")]
    public ChallengeDetails Challenge { get; set; } = new();

    [JsonPropertyName("challengeJourney")]
    public SupportedJourney ChallengeJourney { get; set; } = new();

    [JsonPropertyName("nextChallengeJourney")]
    public NextJourney? NextChallengeJourney { get; set; }

    [JsonPropertyName("userErrors")]
    public List<UserErrorMessage>? UserErrors { get; set; }
}
