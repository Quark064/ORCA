using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<CatalogRewardState>))]
public enum CatalogRewardState
{
    Unrecognized,
    Accepted,
    Acceptable,
    [JsonStringEnumMemberName("INPROGRESS")]
    InProgress,
    Unreached
}
