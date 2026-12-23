using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.SideOrder;

public class SideOrderTryReference
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class SideOrderTryResult : SideOrderTryReference
{
    [JsonPropertyName("cause")]
    public int? Cause { get; set; }

    [JsonPropertyName("clearTimeSec")]
    public double? ClearTimeSec { get; set; }

    [JsonPropertyName("enemy")]
    public SideOrderEnemy? Enemy { get; set; }

    [JsonPropertyName("floor")]
    public int Floor { get; set; }

    [JsonPropertyName("nextTryResult")]
    public SideOrderTryReference? NextTryResult { get; set; }

    [JsonPropertyName("palette")]
    public SideOrderPalette Palette { get; set; } = new();

    [JsonPropertyName("playedTime")]
    public string? PlayedTime { get; set; }

    [JsonPropertyName("previousTryResult")]
    public SideOrderTryReference? PreviousTryResult { get; set; }

    [JsonPropertyName("primaryChipUsageRate")]
    public SideOrderChipUsageRate? PrimaryChipUsageRate { get; set; }

    [JsonPropertyName("result")]
    public int Result { get; set; }

    [JsonPropertyName("score")]
    public int Score { get; set; }

    [JsonPropertyName("secondaryChipUsageRate")]
    public SideOrderChipUsageRate? SecondaryChipUsageRate { get; set; }

    [JsonPropertyName("slots")]
    public List<SideOrderDroneAction> Slots { get; set; } = [];

    [JsonPropertyName("specialWeapon")]
    public SpecialWeapon SpecialWeapon { get; set; } = new();

    [JsonPropertyName("subWeapon")]
    public SubWeapon SubWeapon { get; set; } = new();
}

public class SideOrderDroneAction
{
    [JsonPropertyName("image")]
    public Image? Image { get; set; }

    [JsonPropertyName("isEmpty")]
    public bool IsEmpty { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

public class SideOrderEnemy
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("isPortal")]
    public bool? IsPortal { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
