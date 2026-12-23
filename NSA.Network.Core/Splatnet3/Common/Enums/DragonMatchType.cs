using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<DragonMatchType>))]
public enum DragonMatchType
{
    Unrecognized,
    Normal,
    Decuple,
    Dragon,
    DoubleDragon
}
