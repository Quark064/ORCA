using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Coop;

public class RefetchableCoopHistoryCoopResult : GraphQuery
{
    public override string RequestHash => "bdb796803793ada1ee2ea28e2034a31f5c231448e80f5c992e94b021807f40f8";
}

public class RefetchableCoopHistoryCoopResultResponse : GraphQLResponse<CoopHistoryData>
{
}
