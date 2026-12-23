using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class DetailFestRecordDetail : GraphQuery<DetailFestRecordDetailVariables>
{
    public override string RequestHash => "a9ed80479a684972bf491ae328ea7f2f50c7064bdbe2f5b8255f3ae116f476d2";

    public required override DetailFestRecordDetailVariables Variables { get; init; }
}

public class DetailFestRecordDetailVariables
{
    [JsonPropertyName("festId")]
    public required string FestId { get; set; }
}

public class DetailFestRecordDetailResponse : GraphQLResponse<DetailFestRecordDetailData>
{
}

public class DetailFestRecordDetailData
{
    [JsonPropertyName("currentPlayer")]
    public FestCurrentPlayer CurrentPlayer { get; set; } = new();

    [JsonPropertyName("fest")]
    public FestDetails? Fest { get; set; }
}
