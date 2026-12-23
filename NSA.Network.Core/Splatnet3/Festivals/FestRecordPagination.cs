using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class FestRecordPagination : GraphQuery<CursorPaginationVariables>
{
    public override string RequestHash => "7ab5d8898c927d9f098254919711f11284a12d21bbf636ad8272fd42acb37f28";

    public required override CursorPaginationVariables Variables { get; init; }
}

public class FestRecordPaginationResponse : GraphQLResponse<FestRecordData>
{
}
