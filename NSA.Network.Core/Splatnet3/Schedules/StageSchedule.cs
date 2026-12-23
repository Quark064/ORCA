using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Events;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Schedules;

public class StageSchedule : GraphQuery
{
    public override string RequestHash => "4d18c17431b591452e7baab6e29d98dcf1bdc5eebe3a7b693d768e80c0d5ccef";
}

public class StageScheduleResponse : GraphQLResponse<StageScheduleData>
{
}

public class StageScheduleData
{
    [JsonPropertyName("bankaraSchedules")]
    public NodeList<BankaraSchedule> BankaraSchedules { get; set; } = new();

    [JsonPropertyName("coopGroupingSchedule")]
    public CoopGroupingSchedule CoopGroupingSchedule { get; set; } = new();

    [JsonPropertyName("currentFest")]
    public ScheduledFest? CurrentFest { get; set; }

    [JsonPropertyName("currentPlayer")]
    public PlayerIcon CurrentPlayer { get; set; } = new();

    [JsonPropertyName("eventSchedules")]
    public NodeList<LeagueMatchSchedule> EventSchedules { get; set; } = new();

    [JsonPropertyName("festSchedules")]
    public NodeList<FestSchedule> FestSchedules { get; set; } = new();

    [JsonPropertyName("regularSchedules")]
    public NodeList<RegularSchedule> RegularSchedules { get; set; } = new();

    [JsonPropertyName("vsStages")]
    public NodeList<ScheduleStageStats> VsStages { get; set; } = new();

    [JsonPropertyName("xSchedules")]
    public NodeList<XSchedule> XSchedules { get; set; } = new();
}

public class ScheduledStage : VsStage
{
    [JsonPropertyName("vsStageId")]
    public int VsStageId { get; set; }
}

public class ScheduleStageStats : VsStageSummary
{
    [JsonPropertyName("originalImage")]
    public Image OriginalImage { get; set; } = new();

    [JsonPropertyName("stats")]
    public StageWinRates? Stats { get; set; }

    [JsonPropertyName("vsStageId")]
    public int VsStageId { get; set; }
}

public class PlayerIcon
{
    [JsonPropertyName("userIcon")]
    public Image UserIcon { get; set; } = new();
}

public class ScheduledCoopStage : CoopStage
{
    [JsonPropertyName("thumbnailImage")]
    public Image ThumbnailImage { get; set; } = new();
}

public class ScheduledFest
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("midtermTime")]
    public string MidtermTime { get; set; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;

    [JsonPropertyName("state")]
    public FestState State { get; set; }

    [JsonPropertyName("teams")]
    public List<ScheduledFestTeam> Teams { get; set; } = [];

    [JsonPropertyName("timetable")]
    public List<FestTimetableEntry>? Timetable { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("tricolorStages")]
    public List<VsStage>? TricolorStages { get; set; }
}

public class FestTimetableEntry : TimePeriod
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("festMatchSettings")]
    public List<FestTimetableSetting>? FestMatchSettings { get; set; }
}

public class FestTimetableSetting
{
    [JsonPropertyName("vsStages")]
    public List<VsStage> VsStages { get; set; } = [];
}

public class ScheduledFestTeam
{
    [JsonPropertyName("color")]
    public Color Color { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("myVoteState")]
    public FestVoteState? MyVoteState { get; set; }
}

public class ScheduledLeagueMatchEvent : LeagueMatchEvent
{
    [JsonPropertyName("leagueMatchEventId")]
    public string LeagueMatchEventId { get; set; } = string.Empty;
}

public class ScheduledLeagueMatchSetting
{
    [JsonPropertyName("__isVsSetting")]
    public string IsVsSetting { get; set; } = string.Empty;

    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("bankaraMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BankaraMatchMode? BankaraMode { get; set; }

    [JsonPropertyName("festMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FestMatchMode? FestMode { get; set; }

    [JsonPropertyName("leagueMatchEvent")]
    public ScheduledLeagueMatchEvent LeagueMatchEvent { get; set; } = new();

    [JsonPropertyName("vsRule")]
    public VsRule VsRule { get; set; } = new();

    [JsonPropertyName("vsStages")]
    public List<ScheduledStage> VsStages { get; set; } = [];
}

public class BankaraSchedule
{
    [JsonPropertyName("bankaraMatchSettings")]
    public List<VsSetting>? BankaraMatchSettings { get; set; }

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("festMatchSettings")]
    public List<FestSettingReference>? FestMatchSettings { get; set; }

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}

public class FestSchedule
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("festMatchSettings")]
    public List<VsSetting>? FestMatchSettings { get; set; }

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}

public class RegularSchedule
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("festMatchSettings")]
    public List<FestSettingReference>? FestMatchSettings { get; set; }

    [JsonPropertyName("regularMatchSetting")]
    public VsSetting? RegularMatchSetting { get; set; }

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}

public class XSchedule
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("festMatchSettings")]
    public List<FestSettingReference>? FestMatchSettings { get; set; }

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;

    [JsonPropertyName("xMatchSetting")]
    public VsSetting? XMatchSetting { get; set; }
}

public class VsSetting
{
    [JsonPropertyName("__isVsSetting")]
    public string IsVsSetting { get; set; } = string.Empty;

    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("bankaraMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BankaraMatchMode? BankaraMode { get; set; }

    [JsonPropertyName("festMode")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FestMatchMode? FestMode { get; set; }

    [JsonPropertyName("vsRule")]
    public VsRule VsRule { get; set; } = new();

    [JsonPropertyName("vsStages")]
    public List<ScheduledStage> VsStages { get; set; } = [];
}

public class FestSettingReference
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;
}

public class CoopGroupingSchedule
{
    [JsonPropertyName("bannerImage")]
    public Image? BannerImage { get; set; }

    [JsonPropertyName("bigRunSchedules")]
    public NodeList<CoopEventSchedule> BigRunSchedules { get; set; } = new();

    [JsonPropertyName("regularSchedules")]
    public NodeList<CoopRegularSchedule> RegularSchedules { get; set; } = new();

    [JsonPropertyName("teamContestSchedules")]
    public NodeList<CoopEventSchedule> TeamContestSchedules { get; set; } = new();
}

public class CoopEventSchedule
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("setting")]
    public CoopEventSetting? Setting { get; set; }

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}

public class CoopRegularSchedule
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("setting")]
    public CoopRegularSetting? Setting { get; set; }

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}

public class CoopEventSetting
{
    [JsonPropertyName("__isCoopSetting")]
    public string IsCoopSetting { get; set; } = string.Empty;

    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("boss")]
    public CoopEnemySummary Boss { get; set; } = new();

    [JsonPropertyName("coopStage")]
    public ScheduledCoopStage CoopStage { get; set; } = new();

    [JsonPropertyName("rule")]
    public CoopRule Rule { get; set; }

    [JsonPropertyName("weapons")]
    public List<CoopSupplyWeapon> Weapons { get; set; } = [];
}

public class CoopRegularSetting
{
    [JsonPropertyName("__isCoopSetting")]
    public string IsCoopSetting { get; set; } = string.Empty;

    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("boss")]
    public CoopEnemySummary Boss { get; set; } = new();

    [JsonPropertyName("coopStage")]
    public ScheduledCoopStage CoopStage { get; set; } = new();

    [JsonPropertyName("weapons")]
    public List<CoopSupplyWeapon> Weapons { get; set; } = [];
}

public class LeagueMatchSchedule
{
    [JsonPropertyName("leagueMatchSetting")]
    public ScheduledLeagueMatchSetting LeagueMatchSetting { get; set; } = new();

    [JsonPropertyName("timePeriods")]
    public List<TimePeriod> TimePeriods { get; set; } = [];
}

public class TimePeriod
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}
