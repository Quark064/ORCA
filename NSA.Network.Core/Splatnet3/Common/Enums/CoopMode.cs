using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<CoopMode>))]
public enum CoopMode
{
    Unrecognized,
    Regular,
    PrivateCustom,
    PrivateScenario,
    Limited
}
