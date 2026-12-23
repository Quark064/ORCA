using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Events;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Events;

public class EventMatchRankingSeasonRefetch : GraphQuery<EventMatchRankingSeasonRefetchVariables>
{
    public override string RequestHash => "5b563e5fb86ff7e537cc1ed86485049a41a710ca79af9c38113d41dda1d54643";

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

public class LeagueMatchRankingPage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("leagueMatchRankingTimePeriodGroups")]
    public Connection<LeagueMatchRankingTimePeriodGroup> LeagueMatchRankingTimePeriodGroups { get; set; } = new();

    [JsonPropertyName("seasonName")]
    public string SeasonName { get; set; } = string.Empty;
}
