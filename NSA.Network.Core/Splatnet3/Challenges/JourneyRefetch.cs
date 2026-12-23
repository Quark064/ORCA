using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class JourneyRefetch : GraphQuery<JourneyRefetchVariables>
{
    public override string RequestHash => "d5fc5dd3a144139e89815b9e3af6499f58e5fc5185876840dd6edadb0ca214b4";

    public required override JourneyRefetchVariables Variables { get; init; }
}

public class JourneyRefetchVariables
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class JourneyRefetchResponse : GraphQLResponse<JourneyData>
{
}
