using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

// The published schema does not specify the pagination variables for this operation.
public class CoopRecordBigRunRecordContainerPagination : GraphQuery
{
    public override string RequestHash => "4e357d607d98fa3b0f919f3aa0061af717c55c16017e31040647159bdb14601b";
}

public class CoopRecordBigRunRecordContainerPaginationResponse : GraphQLResponse<CoopRecordBigRunRecordContainerPaginationData>
{
}

public class CoopRecordBigRunRecordContainerPaginationData
{
    [JsonPropertyName("coopRecord")]
    public CoopBigRunPage CoopRecord { get; set; } = new();
}

public class CoopBigRunPage
{
    [JsonPropertyName("bigRunRecord")]
    public CoopBigRunRecord BigRunRecord { get; set; } = new();
}
