using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Replays;

public class ReplayUploadedReplayListRefetch : GraphQuery
{
    public override string RequestHash => "1e42b2238c385b5db29717b98d0df5934c75e8807545091d97200127ed1ecef0";
}

public class ReplayUploadedReplayListRefetchResponse : GraphQLResponse<ReplayData>
{
}
