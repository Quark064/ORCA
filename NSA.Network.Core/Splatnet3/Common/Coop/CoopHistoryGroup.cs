using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Coop;

public class CoopMatchReference
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class CoopMatchPager : CoopMatchReference
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("nextHistoryDetail")]
    public CoopMatchReference? NextHistoryDetail { get; set; }

    [JsonPropertyName("previousHistoryDetail")]
    public CoopMatchReference? PreviousHistoryDetail { get; set; }
}

public class CoopMatchSummary : CoopMatchReference
{
    [JsonPropertyName("afterGrade")]
    public CoopGrade? AfterGrade { get; set; }

    [JsonPropertyName("afterGradePoint")]
    public int? AfterGradePoint { get; set; }

    [JsonPropertyName("bossResult")]
    public CoopBossSummary? BossResult { get; set; }

    [JsonPropertyName("coopStage")]
    public CoopStageSummary CoopStage { get; set; } = new();

    [JsonPropertyName("dangerRate")]
    public double DangerRate { get; set; }

    [JsonPropertyName("gradePointDiff")]
    public CoopGradePointDiff GradePointDiff { get; set; }

    [JsonPropertyName("memberResults")]
    public List<CoopDeliveryResult> MemberResults { get; set; } = [];

    [JsonPropertyName("myResult")]
    public CoopDeliveryResult MyResult { get; set; } = new();

    [JsonPropertyName("nextHistoryDetail")]
    public CoopMatchReference? NextHistoryDetail { get; set; }

    [JsonPropertyName("previousHistoryDetail")]
    public CoopMatchReference? PreviousHistoryDetail { get; set; }

    [JsonPropertyName("resultWave")]
    public int ResultWave { get; set; }

    [JsonPropertyName("waveResults")]
    public List<CoopWaveSummary> WaveResults { get; set; } = [];

    [JsonPropertyName("weapons")]
    public List<CoopSupplyWeapon> Weapons { get; set; } = [];
}

public class CoopMatchId : CoopMatchReference
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;
}

public class CoopDeliveryResult
{
    [JsonPropertyName("deliverCount")]
    public int DeliverCount { get; set; }
}

public class CoopWaveSummary
{
    [JsonPropertyName("teamDeliverCount")]
    public int? TeamDeliverCount { get; set; }
}

public class CoopHistoryGroup
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("highestResult")]
    public CoopGroupHighestResult HighestResult { get; set; } = new();

    [JsonPropertyName("historyDetails")]
    public NodeList<CoopMatchSummary> HistoryDetails { get; set; } = new();

    [JsonPropertyName("mode")]
    public CoopMode Mode { get; set; }

    [JsonPropertyName("playCount")]
    public int PlayCount { get; set; }

    [JsonPropertyName("rule")]
    public CoopRule Rule { get; set; }

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}

public class FirstCoopHistoryGroup
{
    [JsonPropertyName("historyDetails")]
    public NodeList<CoopMatchId> HistoryDetails { get; set; } = new();
}

public class CoopGroupHighestResult
{
    [JsonPropertyName("grade")]
    public CoopGrade Grade { get; set; } = new();

    [JsonPropertyName("gradePoint")]
    public int GradePoint { get; set; }

    [JsonPropertyName("jobScore")]
    public int JobScore { get; set; }

    [JsonPropertyName("trophy")]
    public CoopTrophy? Trophy { get; set; }
}
