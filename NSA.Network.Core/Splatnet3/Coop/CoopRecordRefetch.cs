using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopRecordRefetch : GraphQuery
{
    public override string RequestHash => "b43e1e3fcfd8aeca37a32009c2f85d89d74b20cb566b68a846d50a7e9a494685";
}

public class CoopRecordRefetchResponse : GraphQLResponse<CoopRecordRefetchData>
{
}

public class CoopRecordRefetchData
{
    [JsonPropertyName("coopRecord")]
    public CoopRecordSummary CoopRecord { get; set; } = new();
}
