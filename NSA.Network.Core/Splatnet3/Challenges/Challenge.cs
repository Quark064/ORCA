using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Challenges;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class Challenge : GraphQuery
{
    public override string RequestHash => "65252c7bbca148daf34de9a884e651bf9a5c1880a23f3d1e175a33f146b9f6dc";
}

public class ChallengeResponse : GraphQLResponse<ChallengeData>
{
}

public class ChallengeData
{
    [JsonPropertyName("challenge")]
    public ChallengeHome Challenge { get; set; } = new();
}
