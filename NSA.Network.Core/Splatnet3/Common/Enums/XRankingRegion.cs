using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<XRankingRegion>))]
public enum XRankingRegion
{
    Unrecognized,
    Pacific,
    Atlantic
}

[JsonConverter(typeof(SplatnetEnumConverter<RankDiff>))]
public enum RankDiff
{
    Unrecognized,
    Up,
    Down,
    Keep
}
