using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Outfits;

public class MyOutfitCommonDataFilteringCondition : GraphQuery
{
    public override string RequestHash => "ac20c44a952131cb0c9d00eda7bc1a84c1a99546f0f1fc170212d5a6bb51a426";
}

public class MyOutfitCommonDataFilteringConditionResponse : GraphQLResponse<MyOutfitCommonDataFilteringConditionData>
{
}

public class MyOutfitCommonDataFilteringConditionData
{
    [JsonPropertyName("brands")]
    public NodeList<OutfitBrand> Brands { get; set; } = new();

    [JsonPropertyName("gearPowers")]
    public NodeList<OutfitGearPower> GearPowers { get; set; } = new();

    [JsonPropertyName("specialWeapons")]
    public NodeList<OutfitSpecialWeapon> SpecialWeapons { get; set; } = new();

    [JsonPropertyName("subWeapons")]
    public NodeList<OutfitSubWeapon> SubWeapons { get; set; } = new();

    [JsonPropertyName("weaponCategories")]
    public NodeList<OutfitWeaponCategory> WeaponCategories { get; set; } = new();
}
