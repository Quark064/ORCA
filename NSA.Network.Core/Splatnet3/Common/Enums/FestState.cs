using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<FestState>))]
public enum FestState
{
    Unrecognized,
    Scheduled,
    FirstHalf,
    SecondHalf,
    Closed
}
