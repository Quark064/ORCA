using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Players;

public class BattleCurrentPlayer
{
    [JsonPropertyName("species")]
    public Species Species { get; set; }

    [JsonPropertyName("weapon")]
    public WeaponSpecial Weapon { get; set; } = new();
}

public class FestCurrentPlayer
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("userIcon")]
    public Image UserIcon { get; set; } = new();
}

public class PlayerProfile
{
    [JsonPropertyName("__isPlayer")]
    public string IsPlayer { get; set; } = string.Empty;

    [JsonPropertyName("byname")]
    public string Byname { get; set; } = string.Empty;

    [JsonPropertyName("clothingGear")]
    public ReplayGear ClothingGear { get; set; } = new();

    [JsonPropertyName("headGear")]
    public ReplayGear HeadGear { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("nameId")]
    public string NameId { get; set; } = string.Empty;

    [JsonPropertyName("nameplate")]
    public Nameplate Nameplate { get; set; } = new();

    [JsonPropertyName("shoesGear")]
    public ReplayGear ShoesGear { get; set; } = new();

    [JsonPropertyName("userIcon")]
    public Image UserIcon { get; set; } = new();

    [JsonPropertyName("weapon")]
    public Weapon Weapon { get; set; } = new();
}

public class PlayerEquipment
{
    [JsonPropertyName("clothingGear")]
    public ClothingGear ClothingGear { get; set; } = new();

    [JsonPropertyName("headGear")]
    public HeadGear HeadGear { get; set; } = new();

    [JsonPropertyName("shoesGear")]
    public ShoesGear ShoesGear { get; set; } = new();

    [JsonPropertyName("weapon")]
    public EquippedWeapon Weapon { get; set; } = new();
}
