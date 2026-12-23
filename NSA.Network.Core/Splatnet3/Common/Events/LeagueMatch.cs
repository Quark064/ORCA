using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.Enums;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Events;

public class ReplayLeagueMatch
{
    [JsonPropertyName("leagueMatchEvent")]
    public LeagueMatchEventSummary? LeagueMatchEvent { get; set; }
}

public class LeagueMatchEventSummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class LeagueMatchEvent : LeagueMatchEventSummary
{
    [JsonPropertyName("desc")]
    public string Desc { get; set; } = string.Empty;

    [JsonPropertyName("regulation")]
    public string Regulation { get; set; } = string.Empty;

    [JsonPropertyName("regulationUrl")]
    public string? RegulationUrl { get; set; }
}

public class LeagueMatchHistoryGroup
{
    [JsonPropertyName("leagueMatchEvent")]
    public LeagueMatchEventSummary LeagueMatchEvent { get; set; } = new();

    [JsonPropertyName("measurementState")]
    public XMatchMeasurementState? MeasurementState { get; set; }

    [JsonPropertyName("myLeaguePower")]
    public double? MyLeaguePower { get; set; }

    [JsonPropertyName("teamComposition")]
    public LeagueMatchTeamComposition TeamComposition { get; set; }

    [JsonPropertyName("vsRule")]
    public VsRule VsRule { get; set; } = new();
}

public class EventMatchSummary
{
    [JsonPropertyName("leagueMatchEvent")]
    public LeagueMatchEventSummary LeagueMatchEvent { get; set; } = new();

    [JsonPropertyName("vsRule")]
    public VsRule VsRule { get; set; } = new();
}
