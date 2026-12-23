using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.Records;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.SideOrder;

public class SideOrderPalette
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image? Image { get; set; }

    [JsonPropertyName("isHachi")]
    public bool? IsHachi { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("sideOrderPaletteId")]
    public string? SideOrderPaletteId { get; set; }

    [JsonPropertyName("weapon")]
    public WeaponSummary? Weapon { get; set; }
}

public class SideOrderPaletteRecord
{
    [JsonPropertyName("clearCount")]
    public int ClearCount { get; set; }

    [JsonPropertyName("clearOrder")]
    public int? ClearOrder { get; set; }

    [JsonPropertyName("fastestTryResult")]
    public SideOrderTryResult? FastestTryResult { get; set; }

    [JsonPropertyName("highestFloor")]
    public int HighestFloor { get; set; }

    [JsonPropertyName("palette")]
    public SideOrderPalette Palette { get; set; } = new();

    [JsonPropertyName("reward")]
    public SideOrderWallpaperReward? Reward { get; set; }
}

public class SideOrderWallpaperReward : WallpaperReward
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
