using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<FestDragonCert>))]
public enum FestDragonCert
{
    Unrecognized,
    None,
    Dragon,
    DoubleDragon
}
