using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<AwardRank>))]
public enum AwardRank
{
    Unrecognized,
    Gold,
    Silver
}
