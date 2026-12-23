using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Events;

public class EventMatchRankingPagination : GraphQuery<CursorPaginationVariables>
{
    public override string RequestHash => "2af24574aa0a883f8ce3eabb740816d2129feceb0a62f95ec46dc0bfe1b8aeb8";

    public required override CursorPaginationVariables Variables { get; init; }
}

public class EventMatchRankingPaginationResponse : GraphQLResponse<EventMatchRankingData>
{
}
