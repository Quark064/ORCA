using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<XMatchMeasurementState>))]
public enum XMatchMeasurementState
{
    Unrecognized,
    Completed,
    [JsonStringEnumMemberName("INPROGRESS")]
    InProgress
}
