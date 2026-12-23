using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class DetailFestRefetch : GraphQuery<DetailFestRefetchVariables>
{
    public override string RequestHash => "dc5c1890cec78094d919e71621e9b4bc1ee06cfa99812dcacb401b8116a1ccad";

    public required override DetailFestRefetchVariables Variables { get; init; }
}

public class DetailFestRefetchVariables
{
    [JsonPropertyName("festId")]
    public required string FestId { get; set; }
}

public class DetailFestRefetchResponse : GraphQLResponse<DetailFestRecordDetailData>
{
}
