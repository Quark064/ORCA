using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.Events;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Events;

public class EventMatchRankingPeriod : GraphQuery<EventMatchRankingPeriodVariables>
{
    public override string RequestHash => "ad4097d5fb900b01f12dffcb02228ef6c20ddbfba41f0158bb91e845335c708e";

    public required override EventMatchRankingPeriodVariables Variables { get; init; }
}

public class EventMatchRankingPeriodVariables
{
    [JsonPropertyName("eventMatchRankingPeriodId")]
    public required string EventMatchRankingPeriodId { get; set; }
}

public class EventMatchRankingPeriodResponse : GraphQLResponse<EventMatchRankingPeriodData>
{
}

public class EventMatchRankingPeriodData
{
    [JsonPropertyName("rankingPeriod")]
    public LeagueMatchRankingPeriod? RankingPeriod { get; set; }
}

public class LeagueMatchRankingPeriod
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("leagueMatchSetting")]
    public EventMatchSetting LeagueMatchSetting { get; set; } = new();

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;

    [JsonPropertyName("teams")]
    public List<LeagueMatchRankingTeam> Teams { get; set; } = [];
}

public class EventMatchSetting
{
    [JsonPropertyName("leagueMatchEvent")]
    public LeagueMatchEvent LeagueMatchEvent { get; set; } = new();

    [JsonPropertyName("vsRule")]
    public VsRule VsRule { get; set; } = new();

    [JsonPropertyName("vsStages")]
    public List<VsStage> VsStages { get; set; } = [];
}

public class LeagueMatchRankingTeam
{
    [JsonPropertyName("details")]
    public NodeList<LeagueMatchRankingDetail> Details { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("teamComposition")]
    public LeagueMatchTeamComposition TeamComposition { get; set; }
}

public class LeagueMatchRankingDetail
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("players")]
    public List<LeagueMatchRankingPlayer> Players { get; set; } = [];

    [JsonPropertyName("power")]
    public double Power { get; set; }

    [JsonPropertyName("rank")]
    public int Rank { get; set; }
}

public class LeagueMatchRankingPlayer
{
    [JsonPropertyName("__isPlayer")]
    public string IsPlayer { get; set; } = string.Empty;

    [JsonPropertyName("byname")]
    public string Byname { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("nameId")]
    public string NameId { get; set; } = string.Empty;

    [JsonPropertyName("nameplate")]
    public Nameplate Nameplate { get; set; } = new();

    [JsonPropertyName("weapon")]
    public RankingWeapon Weapon { get; set; } = new();
}
