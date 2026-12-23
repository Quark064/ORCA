using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Battles;

public class BattleTeamSummary
{
    [JsonPropertyName("result")]
    public BattleScore? Result { get; set; }
}

public class BattleScore
{
    [JsonPropertyName("paintPoint")]
    public int? PaintPoint { get; set; }

    [JsonPropertyName("score")]
    public int? Score { get; set; }
}

public class BattlePlayerSummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("weapon")]
    public WeaponSummary Weapon { get; set; } = new();
}

public class FirstBattlePlayer
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("weapon")]
    public WeaponSpecial Weapon { get; set; } = new();
}

public class ReplayPlayer : BattlePlayerSummary
{
    [JsonPropertyName("__isPlayer")]
    public string IsPlayer { get; set; } = string.Empty;

    [JsonPropertyName("byname")]
    public string Byname { get; set; } = string.Empty;

    [JsonPropertyName("clothingGear")]
    public ReplayGear ClothingGear { get; set; } = new();

    [JsonPropertyName("festGrade")]
    public string? FestGrade { get; set; }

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
}

public class LatestBattlePlayer : BattlePlayerSummary
{
    [JsonPropertyName("festGrade")]
    public string? FestGrade { get; set; }
}
