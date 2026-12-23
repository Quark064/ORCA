using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<Judgement>))]
public enum Judgement
{
    Unrecognized,
    Win,
    Lose,
    ExemptedLose,
    DeemedLose,
    Draw
}
