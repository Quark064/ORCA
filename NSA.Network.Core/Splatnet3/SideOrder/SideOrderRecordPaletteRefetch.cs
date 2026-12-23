using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderRecordPaletteRefetch : GraphQuery
{
    public override string RequestHash => "5399ad25d4092e9811f7051d826d70479c4589b0e438bc74f749542ba6291a7f";
}

public class SideOrderRecordPaletteRefetchResponse : GraphQLResponse<SideOrderRecordPaletteData>
{
}
