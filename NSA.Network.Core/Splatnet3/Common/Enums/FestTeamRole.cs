using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<FestTeamRole>))]
public enum FestTeamRole
{
    Unrecognized,
    Attack,
    Defense
}
