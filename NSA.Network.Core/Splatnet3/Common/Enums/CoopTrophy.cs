using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<CoopTrophy>))]
public enum CoopTrophy
{
    Unrecognized,
    Gold,
    Silver,
    Bronze
}
