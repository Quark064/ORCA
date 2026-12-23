using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Coop;

public class CoopRecords
{
    [JsonPropertyName("bigRunRecord")]
    public CoopBigRunRecord BigRunRecord { get; set; } = new();

    [JsonPropertyName("teamContestRecord")]
    public CoopTeamContestRecord TeamContestRecord { get; set; } = new();
}

public class CoopBigRunRecord
{
    [JsonPropertyName("records")]
    public Connection<CoopBigRunRecordItem> Records { get; set; } = new();
}

public class CoopBigRunRecordItem
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("coopStage")]
    public CoopStage CoopStage { get; set; } = new();

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("highestGrade")]
    public CoopGrade HighestGrade { get; set; } = new();

    [JsonPropertyName("highestGradePoint")]
    public int HighestGradePoint { get; set; }

    [JsonPropertyName("highestJobScore")]
    public int HighestJobScore { get; set; }

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;

    [JsonPropertyName("trophy")]
    public CoopTrophy? Trophy { get; set; }
}

public class CoopTeamContestRecord
{
    [JsonPropertyName("attend")]
    public int Attend { get; set; }

    [JsonPropertyName("bronze")]
    public int Bronze { get; set; }

    [JsonPropertyName("gold")]
    public int Gold { get; set; }

    [JsonPropertyName("silver")]
    public int Silver { get; set; }
}
