using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderRecordEnemyRefetch : GraphQuery
{
    public override string RequestHash => "bfea918aa902a9241e929f1e1e873eafd01912d9b7687a4b35385370a54c6af1";
}

public class SideOrderRecordEnemyRefetchResponse : GraphQLResponse<SideOrderRecordEnemyData>
{
}
