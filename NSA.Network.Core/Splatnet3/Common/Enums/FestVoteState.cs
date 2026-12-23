using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<FestVoteState>))]
public enum FestVoteState
{
    Unrecognized,
    Voted,
    PreVoted
}
