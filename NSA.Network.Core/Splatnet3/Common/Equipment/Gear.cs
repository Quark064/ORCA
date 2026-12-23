using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Equipment;

public class CatalogGear
{
    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("primaryGearPower")]
    public GearPower PrimaryGearPower { get; set; } = new();
}

public class MonthlyGear
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class GearSummary
{
    [JsonPropertyName("additionalGearPowers")]
    public List<GearPower> AdditionalGearPowers { get; set; } = [];

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("primaryGearPower")]
    public GearPower PrimaryGearPower { get; set; } = new();
}

public class ReplayGear : GearSummary
{
    [JsonPropertyName("__isGear")]
    public string IsGear { get; set; } = string.Empty;
}

public class ShopGear : GearSummary
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("brand")]
    public ShopBrand Brand { get; set; } = new();
}

public class OwnedGear : GearSummary
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;
}

public class OutfitGear
{
    [JsonPropertyName("__isGear")]
    public string IsGear { get; set; } = string.Empty;

    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("additionalGearPowers")]
    public List<OutfitGearPower> AdditionalGearPowers { get; set; } = [];

    [JsonPropertyName("brand")]
    public OutfitBrand Brand { get; set; } = new();

    [JsonPropertyName("clothingGearId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ClothingGearId { get; set; }

    [JsonPropertyName("headGearId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? HeadGearId { get; set; }

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("primaryGearPower")]
    public OutfitGearPower PrimaryGearPower { get; set; } = new();

    [JsonPropertyName("rarity")]
    public int Rarity { get; set; }

    [JsonPropertyName("shoesGearId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ShoesGearId { get; set; }

    [JsonPropertyName("stats")]
    public GearRecordStats? Stats { get; set; }
}

public class GearReward
{
    [JsonPropertyName("gear")]
    public MonthlyGear Gear { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class GearRecordStats
{
    [JsonPropertyName("exp")]
    public int Exp { get; set; }
}

public class ClothingGear
{
    [JsonPropertyName("additionalGearPowers")]
    public List<GearPower> AdditionalGearPowers { get; set; } = [];

    [JsonPropertyName("clothingGearId")]
    public int ClothingGearId { get; set; }

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("primaryGearPower")]
    public GearPower PrimaryGearPower { get; set; } = new();
}

public class HeadGear
{
    [JsonPropertyName("additionalGearPowers")]
    public List<GearPower> AdditionalGearPowers { get; set; } = [];

    [JsonPropertyName("headGearId")]
    public int HeadGearId { get; set; }

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("primaryGearPower")]
    public GearPower PrimaryGearPower { get; set; } = new();
}

public class ShoesGear
{
    [JsonPropertyName("additionalGearPowers")]
    public List<GearPower> AdditionalGearPowers { get; set; } = [];

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("primaryGearPower")]
    public GearPower PrimaryGearPower { get; set; } = new();

    [JsonPropertyName("shoesGearId")]
    public int ShoesGearId { get; set; }
}
