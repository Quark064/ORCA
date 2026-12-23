using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Records;

public class HistoryRecordRefetch : GraphQuery
{
    public override string RequestHash => "a5d80de05d1d4bfce67a1fb0801495d8bc6bba6fd780341cb90ddfeb1249c986";
}

public class HistoryRecordRefetchResponse : GraphQLResponse<HistoryRecordData>
{
}
