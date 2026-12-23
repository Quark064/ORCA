using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Checkin;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Checkin;

public class Checkin : GraphQuery
{
    public override string RequestHash => "6dfce83d02761395758ae21454cb46924e81c22c3f151f91330b0602278a060e";
}

public class CheckinResponse : GraphQLResponse<CheckinData>
{
}

public class CheckinData
{
    [JsonPropertyName("checkinHistories")]
    public List<CheckinHistory> CheckinHistories { get; set; } = [];
}
