using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Battles;

public class VsModeSummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("mode")]
    public string Mode { get; set; } = string.Empty;
}

public class VsMode : VsModeSummary
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class VsRuleSummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class VsRule : VsRuleSummary
{
    [JsonPropertyName("rule")]
    public string Rule { get; set; } = string.Empty;
}

public class VsStage : VsStageSummary
{
    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();
}

public class VsStageSummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class RecordedStage : VsStage
{
    [JsonPropertyName("originalImage")]
    public Image OriginalImage { get; set; } = new();

    [JsonPropertyName("stageId")]
    public int StageId { get; set; }

    [JsonPropertyName("stats")]
    public StageRecordStats? Stats { get; set; }

    [JsonPropertyName("vsStageId")]
    public int VsStageId { get; set; }
}

public class StageRecordStats : StageWinRates
{
    [JsonPropertyName("lastPlayedTime")]
    public string LastPlayedTime { get; set; } = string.Empty;
}

public class StageWinRates
{
    [JsonPropertyName("winRateAr")]
    public double? WinRateAr { get; set; }

    [JsonPropertyName("winRateCl")]
    public double? WinRateCl { get; set; }

    [JsonPropertyName("winRateGl")]
    public double? WinRateGl { get; set; }

    [JsonPropertyName("winRateLf")]
    public double? WinRateLf { get; set; }

    [JsonPropertyName("winRateTw")]
    public double? WinRateTw { get; set; }
}
