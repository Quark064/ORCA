using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<CoopRule>))]
public enum CoopRule
{
    Unrecognized,
    Regular,
    BigRun,
    TeamContest
}
