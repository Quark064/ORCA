using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopRecordPlayHistoryRefetch : GraphQuery
{
    public override string RequestHash => "a473c4d0bcb1bdd119e935dd64b90ee5fc97650f5fea6dbaca3ca8330df319e8";
}

public class CoopRecordPlayHistoryRefetchResponse : GraphQLResponse<CoopRecordData>
{
}
