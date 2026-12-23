using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class JourneyRefetch : GraphQuery<JourneyRefetchVariables>
{
    public override string RequestHash => "10f2d2907537c27dd1e941bf74d2dd111a26acfd859d3ed8ef4735bef1928b11";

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
