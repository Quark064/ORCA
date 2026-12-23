using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<CoopGradePointDiff>))]
public enum CoopGradePointDiff
{
    Unrecognized,
    Up,
    Down
}
