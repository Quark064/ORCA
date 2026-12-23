using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Challenges;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class Challenge : GraphQuery
{
    public override string RequestHash => "4bab7a084fc42a2fe22d78498ce7e429dc9b0c994db87985bdf64a1566612b03";
}

public class ChallengeResponse : GraphQLResponse<ChallengeData>
{
}

public class ChallengeData
{
    [JsonPropertyName("challenge")]
    public ChallengeHome Challenge { get; set; } = new();
}
