using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<LeagueMatchTeamComposition>))]
public enum LeagueMatchTeamComposition
{
    Unrecognized,
    Team,
    Pair,
    Solo
}
