using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Events;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Battles;

public class BattleHistoryEntry : BattleReference
{
    [JsonPropertyName("judgement")]
    public Judgement Judgement { get; set; }

    [JsonPropertyName("knockout")]
    public JudgementKnockout? Knockout { get; set; }

    [JsonPropertyName("myTeam")]
    public BattleTeamSummary MyTeam { get; set; } = new();

    [JsonPropertyName("nextHistoryDetail")]
    public BattleReference? NextHistoryDetail { get; set; }

    [JsonPropertyName("previousHistoryDetail")]
    public BattleReference? PreviousHistoryDetail { get; set; }

    [JsonPropertyName("vsMode")]
    public VsModeSummary VsMode { get; set; } = new();

    [JsonPropertyName("vsRule")]
    public VsRuleSummary VsRule { get; set; } = new();

    [JsonPropertyName("vsStage")]
    public VsStage VsStage { get; set; } = new();
}

public class BankaraBattle : BattleHistoryEntry
{
    [JsonPropertyName("bankaraMatch")]
    public BankaraMatchSummary? BankaraMatch { get; set; }

    [JsonPropertyName("player")]
    public BattlePlayerSummary Player { get; set; } = new();

    [JsonPropertyName("udemae")]
    public string? Udemae { get; set; }
}

public class BattleReference
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class FirstBattle : BattleReference
{
    [JsonPropertyName("player")]
    public FirstBattlePlayer Player { get; set; } = new();
}

public class ReplayBattle : BattleReference
{
    [JsonPropertyName("awards")]
    public List<ReplayAward> Awards { get; set; } = [];

    [JsonPropertyName("judgement")]
    public Judgement Judgement { get; set; }

    [JsonPropertyName("knockout")]
    public JudgementKnockout? Knockout { get; set; }

    [JsonPropertyName("leagueMatch")]
    public ReplayLeagueMatch? LeagueMatch { get; set; }

    [JsonPropertyName("myTeam")]
    public BattleTeamSummary MyTeam { get; set; } = new();

    [JsonPropertyName("playedTime")]
    public string PlayedTime { get; set; } = string.Empty;

    [JsonPropertyName("player")]
    public ReplayPlayer Player { get; set; } = new();

    [JsonPropertyName("vsMode")]
    public VsMode VsMode { get; set; } = new();

    [JsonPropertyName("vsRule")]
    public VsRuleSummary VsRule { get; set; } = new();

    [JsonPropertyName("vsStage")]
    public VsStageSummary VsStage { get; set; } = new();
}

public class RankedBattle : BattleHistoryEntry
{
    [JsonPropertyName("player")]
    public BattlePlayerSummary Player { get; set; } = new();
}

public class LatestBattle : BattleHistoryEntry
{
    [JsonPropertyName("bankaraMatch")]
    public BankaraMatchSummary? BankaraMatch { get; set; }

    [JsonPropertyName("player")]
    public LatestBattlePlayer Player { get; set; } = new();

    [JsonPropertyName("udemae")]
    public string? Udemae { get; set; }
}

public class RegularBattle : BattleHistoryEntry
{
    [JsonPropertyName("playedTime")]
    public string PlayedTime { get; set; } = string.Empty;

    [JsonPropertyName("player")]
    public LatestBattlePlayer Player { get; set; } = new();
}

public class PrivateBattle : BattleHistoryEntry
{
    [JsonPropertyName("playedTime")]
    public string PlayedTime { get; set; } = string.Empty;

    [JsonPropertyName("player")]
    public BattlePlayerSummary Player { get; set; } = new();
}

public class BattlePager : BattleReference
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("nextHistoryDetail")]
    public BattleReference? NextHistoryDetail { get; set; }

    [JsonPropertyName("previousHistoryDetail")]
    public BattleReference? PreviousHistoryDetail { get; set; }
}

public class BankaraMatchSummary
{
    [JsonPropertyName("earnedUdemaePoint")]
    public int? EarnedUdemaePoint { get; set; }
}
