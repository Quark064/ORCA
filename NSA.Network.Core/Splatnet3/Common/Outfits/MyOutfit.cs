using NSA.Network.Core.Splatnet3.Common.Equipment;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Outfits;

public class MyOutfit : OutfitDetails
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;
}

public class OutfitDetails
{
    [JsonPropertyName("controlOptionConsole")]
    public PlayControlOption ControlOptionConsole { get; set; } = new();

    [JsonPropertyName("controlOptionHandheld")]
    public PlayControlOption ControlOptionHandheld { get; set; } = new();

    [JsonPropertyName("currentClothingGear")]
    public OutfitGear CurrentClothingGear { get; set; } = new();

    [JsonPropertyName("currentHeadGear")]
    public OutfitGear CurrentHeadGear { get; set; } = new();

    [JsonPropertyName("currentShoesGear")]
    public OutfitGear CurrentShoesGear { get; set; } = new();

    [JsonPropertyName("currentWeapon")]
    public OutfitWeapon CurrentWeapon { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("index")]
    public int Index { get; set; }
}
