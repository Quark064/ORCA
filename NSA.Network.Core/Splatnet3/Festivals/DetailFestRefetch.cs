using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class DetailFestRefetch : GraphQuery<DetailFestRefetchVariables>
{
    public override string RequestHash => "c674025bfebfeb092a818d636323b46298c43e6c965439c919a4ece610fb330e";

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
