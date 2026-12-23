using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Equipment;

public class GearPower
{
    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class ShopGearPower : GearPower
{
    [JsonPropertyName("desc")]
    public string Desc { get; set; } = string.Empty;

    [JsonPropertyName("isEmptySlot")]
    public bool IsEmptySlot { get; set; }
}

public class OutfitGearPower : GearPower
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("gearPowerId")]
    public int GearPowerId { get; set; }

    [JsonPropertyName("power")]
    public double Power { get; set; }
}
