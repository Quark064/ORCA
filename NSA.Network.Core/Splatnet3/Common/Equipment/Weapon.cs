using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Equipment;

public class WeaponSummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class WeaponSpecial
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("specialWeapon")]
    public MaskedSpecialWeapon SpecialWeapon { get; set; } = new();
}

public class Weapon : WeaponSummary
{
    [JsonPropertyName("specialWeapon")]
    public SpecialWeapon SpecialWeapon { get; set; } = new();

    [JsonPropertyName("subWeapon")]
    public SubWeapon SubWeapon { get; set; } = new();
}

public class RankingWeapon : Weapon
{
    [JsonPropertyName("image2d")]
    public Image Image2d { get; set; } = new();

    [JsonPropertyName("image2dThumbnail")]
    public Image Image2dThumbnail { get; set; } = new();

    [JsonPropertyName("image3d")]
    public Image Image3d { get; set; } = new();

    [JsonPropertyName("image3dThumbnail")]
    public Image Image3dThumbnail { get; set; } = new();
}

public class RankingWeaponDetails : RankingWeapon
{
    [JsonPropertyName("weaponCategory")]
    public RankingWeaponCategory WeaponCategory { get; set; } = new();
}

public class HistoryWeapon : WeaponSummary
{
    [JsonPropertyName("weaponCategory")]
    public HistoryWeaponCategory WeaponCategory { get; set; } = new();
}

public class OutfitWeapon : WeaponSummary
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("specialWeapon")]
    public OutfitSpecialWeapon SpecialWeapon { get; set; } = new();

    [JsonPropertyName("stats")]
    public WeaponPaint? Stats { get; set; }

    [JsonPropertyName("subWeapon")]
    public OutfitSubWeapon SubWeapon { get; set; } = new();

    [JsonPropertyName("weaponCategory")]
    public OutfitWeaponCategory WeaponCategory { get; set; } = new();

    [JsonPropertyName("weaponId")]
    public int WeaponId { get; set; }
}

public class EquippedWeapon : Weapon
{
    [JsonPropertyName("weaponId")]
    public int WeaponId { get; set; }
}

public abstract class RecordedWeaponBase
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image2d")]
    public Image Image2d { get; set; } = new();

    [JsonPropertyName("image2dThumbnail")]
    public Image Image2dThumbnail { get; set; } = new();

    [JsonPropertyName("image3d")]
    public Image Image3d { get; set; } = new();

    [JsonPropertyName("image3dThumbnail")]
    public Image Image3dThumbnail { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("weaponId")]
    public int WeaponId { get; set; }
}

public class RecordedWeapon : RecordedWeaponBase
{
    [JsonPropertyName("specialWeapon")]
    public SpecialWeapon SpecialWeapon { get; set; } = new();

    [JsonPropertyName("stats")]
    public WeaponRecordStats? Stats { get; set; }

    [JsonPropertyName("subWeapon")]
    public SubWeapon SubWeapon { get; set; } = new();
}

public class CollectionWeapon : RecordedWeaponBase
{
    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("specialWeapon")]
    public RecordedSpecialWeapon SpecialWeapon { get; set; } = new();

    [JsonPropertyName("stats")]
    public WeaponCollectionStats? Stats { get; set; }

    [JsonPropertyName("subWeapon")]
    public RecordedSubWeapon SubWeapon { get; set; } = new();

    [JsonPropertyName("weaponCategory")]
    public WeaponCategoryReference WeaponCategory { get; set; } = new();
}

public class OwnedWeapon
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("stats")]
    public WeaponPowerStats? Stats { get; set; }
}

public class WeaponPaint
{
    [JsonPropertyName("paint")]
    public int Paint { get; set; }
}

public class WeaponPowerStats
{
    [JsonPropertyName("maxWeaponPower")]
    public double? MaxWeaponPower { get; set; }
}

public class WeaponCollectionStats : WeaponPowerStats
{
    [JsonPropertyName("currentWeaponPowerOrder")]
    public WeaponPowerOrder? CurrentWeaponPowerOrder { get; set; }

    [JsonPropertyName("expToLevelUp")]
    public int ExpToLevelUp { get; set; }

    [JsonPropertyName("level")]
    public int Level { get; set; }

    [JsonPropertyName("paint")]
    public int Paint { get; set; }

    [JsonPropertyName("vibes")]
    public double Vibes { get; set; }

    [JsonPropertyName("win")]
    public int Win { get; set; }
}

public class WeaponRecordStats : WeaponCollectionStats
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("lastUsedTime")]
    public string? LastUsedTime { get; set; }
}

// Only season history selects all four fields; the ranking and weapon queries select subsets.
public class WeaponPowerOrder
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("order")]
    public int? Order { get; set; }

    [JsonPropertyName("weapon")]
    public WeaponSummary? Weapon { get; set; }

    [JsonPropertyName("weaponPower")]
    public double? WeaponPower { get; set; }
}
