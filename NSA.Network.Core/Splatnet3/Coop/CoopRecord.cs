using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopRecord : GraphQuery
{
    public override string RequestHash => "940418e7b67b69420b7af50bdd292639e46fa8240ae57520a9cf7eed05a10760";
}

public class CoopRecordResponse : GraphQLResponse<CoopRecordData>
{
}

public class CoopRecordData
{
    [JsonPropertyName("coopRecord")]
    public CoopRecords CoopRecord { get; set; } = new();
}
