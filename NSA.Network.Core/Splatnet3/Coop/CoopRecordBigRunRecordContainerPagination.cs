using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopRecordBigRunRecordContainerPagination : GraphQuery<CoopRecordBigRunRecordContainerPaginationVariables>
{
    public override string RequestHash => "969a2318546e22dce98ddf83f5b0f3fe976f09b93dfe4bbb4c79d1de0b637b0c";

    public required override CoopRecordBigRunRecordContainerPaginationVariables Variables { get; init; }
}

public class CoopRecordBigRunRecordContainerPaginationVariables : CursorPaginationVariables
{
    public CoopRecordBigRunRecordContainerPaginationVariables() => First = 3;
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
