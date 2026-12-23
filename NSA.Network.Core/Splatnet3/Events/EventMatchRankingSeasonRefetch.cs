using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Events;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Events;

public class EventMatchRankingSeasonRefetch : GraphQuery<EventMatchRankingSeasonRefetchVariables>
{
    public override string RequestHash => "4816aec8e1521392b5a0f595d0f195eb0ddb6f15041e4e6efccea69e5f5551e9";

    public required override EventMatchRankingSeasonRefetchVariables Variables { get; init; }
}

public class EventMatchRankingSeasonRefetchVariables
{
    [JsonPropertyName("cursor")]
    public required string Cursor { get; set; }

    [JsonPropertyName("first")]
    public int First { get; set; } = 5;

    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class EventMatchRankingSeasonRefetchResponse : GraphQLResponse<EventMatchRankingSeasonRefetchData>
{
}

public class EventMatchRankingSeasonRefetchData
{
    [JsonPropertyName("node")]
    public LeagueMatchRankingPage? Node { get; set; }
}

public class LeagueMatchRankingPage : LeagueMatchRankingSeason
{
}
