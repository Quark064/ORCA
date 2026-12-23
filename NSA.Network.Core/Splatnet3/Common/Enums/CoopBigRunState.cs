using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<CoopBigRunState>))]
public enum CoopBigRunState
{
    Unrecognized,
    Scheduled
}
