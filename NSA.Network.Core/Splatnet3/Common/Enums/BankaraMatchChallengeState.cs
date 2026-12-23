using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<BankaraMatchChallengeState>))]
public enum BankaraMatchChallengeState
{
    Unrecognized,
    Succeeded,
    Failed,
    AbortedBySeasonReset,
    AbortedByUdemaeReset
}
