using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Records;

public class HistoryRecordRefetch : GraphQuery
{
    public override string RequestHash => "b51ef6f758787210b2dfa832edb8f4eb26758e5c83dda469c3cd31cb4293a73d";
}

public class HistoryRecordRefetchResponse : GraphQLResponse<HistoryRecordData>
{
}
