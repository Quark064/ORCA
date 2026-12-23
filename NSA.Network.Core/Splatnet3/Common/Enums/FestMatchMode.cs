using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<FestMatchMode>))]
public enum FestMatchMode
{
    Unrecognized,
    Regular,
    Challenge
}
