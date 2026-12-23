using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopRecord : GraphQuery
{
    public override string RequestHash => "56f989a59643642e0799c90d3f6d0457f5f5f72d4444dfae87043c4a23d13043";
}

public class CoopRecordResponse : GraphQLResponse<CoopRecordData>
{
}

public class CoopRecordData
{
    [JsonPropertyName("coopRecord")]
    public CoopRecords CoopRecord { get; set; } = new();
}
