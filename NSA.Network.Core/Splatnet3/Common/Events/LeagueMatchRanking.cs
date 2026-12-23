using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Events;

public class LeagueMatchTimeSlot
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}

public class LeagueMatchRankingSeason
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("leagueMatchRankingTimePeriodGroups")]
    public Connection<LeagueMatchRankingTimePeriodGroup> LeagueMatchRankingTimePeriodGroups { get; set; } = new();

    [JsonPropertyName("seasonName")]
    public string SeasonName { get; set; } = string.Empty;
}

public class LeagueMatchRankingTimePeriodGroup
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("leagueMatchSetting")]
    public EventMatchSummary LeagueMatchSetting { get; set; } = new();

    [JsonPropertyName("timePeriods")]
    public List<LeagueMatchTimeSlot> TimePeriods { get; set; } = [];
}
