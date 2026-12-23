using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderRecordColorChipRefetch : GraphQuery
{
    public override string RequestHash => "dc72553f49be7586e75249a8c939902a81afcf88355969c26730df119f1de177";
}

public class SideOrderRecordColorChipRefetchResponse : GraphQLResponse<SideOrderRecordColorChipData>
{
}
