using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopRecordRefetch : GraphQuery
{
    public override string RequestHash => "563536def9d127eb5c66eef94f9f3e10e5af00b0be6b8faa1692ae259e023fb3";
}

public class CoopRecordRefetchResponse : GraphQLResponse<CoopRecordData>
{
}
