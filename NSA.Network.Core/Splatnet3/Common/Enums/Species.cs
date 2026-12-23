using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<Species>))]
public enum Species
{
    Unrecognized,
    Inkling,
    Octoling
}
