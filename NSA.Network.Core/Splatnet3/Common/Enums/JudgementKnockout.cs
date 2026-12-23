using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<JudgementKnockout>))]
public enum JudgementKnockout
{
    Unrecognized,
    Neither,
    Win,
    Lose
}
