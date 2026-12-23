using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Catalog;

public class CatalogDetails
{
    [JsonPropertyName("bonus")]
    public CatalogBonus Bonus { get; set; } = new();

    [JsonPropertyName("progress")]
    public CatalogProgress Progress { get; set; } = new();

    [JsonPropertyName("seasonEndTime")]
    public string SeasonEndTime { get; set; } = string.Empty;

    [JsonPropertyName("seasonName")]
    public string SeasonName { get; set; } = string.Empty;
}

public class CatalogBonus
{
    [JsonPropertyName("dailyWinPoint")]
    public int DailyWinPoint { get; set; }

    [JsonPropertyName("isBigRun")]
    public bool IsBigRun { get; set; }

    [JsonPropertyName("isFest")]
    public bool IsFest { get; set; }

    [JsonPropertyName("isSeasonClosing")]
    public bool IsSeasonClosing { get; set; }
}

public class CatalogProgress
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("currentPoint")]
    public int CurrentPoint { get; set; }

    [JsonPropertyName("extraReward")]
    public CatalogExtraReward? ExtraReward { get; set; }

    [JsonPropertyName("level")]
    public int Level { get; set; }

    [JsonPropertyName("levelUpPoint")]
    public int LevelUpPoint { get; set; }

    [JsonPropertyName("rewards")]
    public List<CatalogReward> Rewards { get; set; } = [];

    [JsonPropertyName("totalPoint")]
    public int TotalPoint { get; set; }
}

public class CatalogExtraReward
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("item")]
    public CatalogExtraItem Item { get; set; } = new();

    [JsonPropertyName("nextAcceptLevel")]
    public int NextAcceptLevel { get; set; }
}

public class CatalogExtraItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class CatalogItem
{
    [JsonPropertyName("amount")]
    public int Amount { get; set; }

    [JsonPropertyName("clothingGear")]
    public CatalogGear? ClothingGear { get; set; }

    [JsonPropertyName("headGear")]
    public CatalogGear? HeadGear { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("kind")]
    public string Kind { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("primaryGearPower")]
    public GearPower? PrimaryGearPower { get; set; }

    [JsonPropertyName("shoesGear")]
    public CatalogGear? ShoesGear { get; set; }
}

public class CatalogReward
{
    [JsonPropertyName("currentPoint")]
    public int CurrentPoint { get; set; }

    [JsonPropertyName("item")]
    public CatalogItem Item { get; set; } = new();

    [JsonPropertyName("level")]
    public int Level { get; set; }

    [JsonPropertyName("state")]
    public CatalogRewardState State { get; set; }
}
