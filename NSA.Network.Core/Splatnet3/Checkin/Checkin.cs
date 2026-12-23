using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Checkin;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Checkin;

public class Checkin : GraphQuery
{
    public override string RequestHash => "dc832041ee7c499cec8d5ea1f7042eb686792f8bfad5c8f5cd43c24a91f3d9ce";
}

public class CheckinResponse : GraphQLResponse<CheckinData>
{
}

public class CheckinData
{
    [JsonPropertyName("checkinHistories")]
    public List<CheckinHistory> CheckinHistories { get; set; } = [];
}
