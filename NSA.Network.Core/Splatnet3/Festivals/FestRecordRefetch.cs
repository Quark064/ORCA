using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class FestRecordRefetch : GraphQuery
{
    public override string RequestHash => "87ed3300bdecdb51090398d43ee0957e69b7bd1370ac38d03f6c7cb160b4586a";
}

public class FestRecordRefetchResponse : GraphQLResponse<FestRecordData>
{
}
