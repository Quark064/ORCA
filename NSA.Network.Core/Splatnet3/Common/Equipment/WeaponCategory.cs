using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Equipment;

public class RankingWeaponCategory : WeaponCategoryReference
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class RecordedWeaponCategory : WeaponCategoryReference
{
    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class WeaponCategorySummary
{
    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class HistoryWeaponCategory
{
    [JsonPropertyName("category")]
    public string Category { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class OutfitWeaponCategory
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class WeaponCategoryReference
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("weaponCategoryId")]
    public int WeaponCategoryId { get; set; }
}
