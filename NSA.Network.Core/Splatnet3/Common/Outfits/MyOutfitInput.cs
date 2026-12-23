using NSA.Network.Core.Splatnet3.Common.Equipment;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Outfits;

public class MyOutfitInput
{
    [JsonPropertyName("controlOptionConsole")]
    public required PlayControlOption ControlOptionConsole { get; set; }

    [JsonPropertyName("controlOptionHandheld")]
    public required PlayControlOption ControlOptionHandheld { get; set; }

    [JsonPropertyName("weaponId")]
    public required int WeaponId { get; set; }

    [JsonPropertyName("headGearId")]
    public required int HeadGearId { get; set; }

    [JsonPropertyName("clothingGearId")]
    public required int ClothingGearId { get; set; }

    [JsonPropertyName("shoesGearId")]
    public required int ShoesGearId { get; set; }
}
