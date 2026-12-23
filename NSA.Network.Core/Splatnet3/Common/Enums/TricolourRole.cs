using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<TricolourRole>))]
public enum TricolourRole
{
    Unrecognized,
    [JsonStringEnumMemberName("ATTACK1")]
    Attack1,
    [JsonStringEnumMemberName("ATTACK2")]
    Attack2,
    Defense
}
