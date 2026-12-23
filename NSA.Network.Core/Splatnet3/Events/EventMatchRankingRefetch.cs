using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Events;

// SplatNet 3 no longer publishes a separate refetch query for the initial page.
public class EventMatchRankingRefetch : EventMatchRanking
{
}

public class EventMatchRankingRefetchResponse : GraphQLResponse<EventMatchRankingData>
{
}
