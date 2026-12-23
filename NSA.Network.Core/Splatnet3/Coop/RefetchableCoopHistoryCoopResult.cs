using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Coop;

public class RefetchableCoopHistoryCoopResult : GraphQuery
{
    public override string RequestHash => "20d93dfa09d1987b8b8ac9994a71e4c5c9fac2379efd975f4cd9a10f6161580e";
}

public class RefetchableCoopHistoryCoopResultResponse : GraphQLResponse<CoopHistoryData>
{
}
