using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<HeroSupplyWeaponCategory>))]
public enum HeroSupplyWeaponCategory
{
    Unrecognized,
    Main,
    Sub,
    Special,
    None
}
