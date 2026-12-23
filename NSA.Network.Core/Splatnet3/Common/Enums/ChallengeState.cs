using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<ChallengeState>))]
public enum ChallengeState
{
    Unrecognized,
    Supportable,
    Unsupportable
}
