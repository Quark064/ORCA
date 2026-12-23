using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<BankaraMatchMode>))]
public enum BankaraMatchMode
{
    Unrecognized,
    Challenge,
    Open
}
