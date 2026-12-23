using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Events;

public class EventMatchRankingRefetch : GraphQuery
{
    public override string RequestHash => "e9af725879a454fd3d5a191862ec3a544f552ae2d9bff6de6b212ac2676e8e14";
}

public class EventMatchRankingRefetchResponse : GraphQLResponse<EventMatchRankingData>
{
}
