using NSA.Network.Core.Splatnet3.Common.Equipment;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Records;

public class WeaponHistory
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("isMonthly")]
    public bool IsMonthly { get; set; }

    [JsonPropertyName("seasonName")]
    public string SeasonName { get; set; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;

    [JsonPropertyName("weaponCategories")]
    public List<WeaponCategoryUtilRatio> WeaponCategories { get; set; } = [];

    [JsonPropertyName("weapons")]
    public List<WeaponUsage> Weapons { get; set; } = [];
}

public class WeaponCategoryUtilRatio
{
    [JsonPropertyName("utilRatio")]
    public double UtilRatio { get; set; }

    [JsonPropertyName("weaponCategory")]
    public WeaponCategorySummary WeaponCategory { get; set; } = new();

    [JsonPropertyName("weapons")]
    public List<CategoryWeaponUsage> Weapons { get; set; } = [];
}

public class CategoryWeaponUsage
{
    [JsonPropertyName("utilRatio")]
    public double UtilRatio { get; set; }

    [JsonPropertyName("weapon")]
    public HistoryWeapon Weapon { get; set; } = new();
}

public class WeaponUsage
{
    [JsonPropertyName("utilRatio")]
    public double UtilRatio { get; set; }

    [JsonPropertyName("weapon")]
    public WeaponSummary Weapon { get; set; } = new();
}
