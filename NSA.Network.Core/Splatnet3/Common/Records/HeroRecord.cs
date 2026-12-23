using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Records;

public class HeroRecord
{
    [JsonPropertyName("fullReward")]
    public WallpaperReward? FullReward { get; set; }

    [JsonPropertyName("progressComment")]
    public string ProgressComment { get; set; } = string.Empty;

    [JsonPropertyName("progressPhrase")]
    public string ProgressPhrase { get; set; } = string.Empty;

    [JsonPropertyName("progressRate")]
    public double ProgressRate { get; set; }

    [JsonPropertyName("reward")]
    public WallpaperReward? Reward { get; set; }

    [JsonPropertyName("sites")]
    public List<HeroSite> Sites { get; set; } = [];
}

public class WallpaperReward
{
    [JsonPropertyName("downloadImages")]
    public List<DownloadImage> DownloadImages { get; set; } = [];

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("sampleImage")]
    public Image SampleImage { get; set; } = new();
}

public class HeroSite
{
    [JsonPropertyName("clearedStages")]
    public List<HeroStage> ClearedStages { get; set; } = [];

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("progressComment")]
    public string ProgressComment { get; set; } = string.Empty;

    [JsonPropertyName("progressCommentSpeaker")]
    public HeroProgressCommentSpeaker ProgressCommentSpeaker { get; set; }

    [JsonPropertyName("progressRate")]
    public double ProgressRate { get; set; }

    [JsonPropertyName("reward")]
    public WallpaperReward? Reward { get; set; }

    [JsonPropertyName("siteName")]
    public string SiteName { get; set; } = string.Empty;

    [JsonPropertyName("siteNumber")]
    public int SiteNumber { get; set; }
}

public class HeroStage
{
    [JsonPropertyName("bestClearTimeSec")]
    public double BestClearTimeSec { get; set; }

    [JsonPropertyName("bestClearWeapon")]
    public HeroSupplyWeapon BestClearWeapon { get; set; } = new();

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("isBoss")]
    public bool IsBoss { get; set; }

    [JsonPropertyName("stageName")]
    public string StageName { get; set; } = string.Empty;

    [JsonPropertyName("stageNumber")]
    public int StageNumber { get; set; }
}

public class HeroSupplyWeapon
{
    [JsonPropertyName("category")]
    public HeroSupplyWeaponCategory Category { get; set; }

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
