using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<HeroProgressCommentSpeaker>))]
public enum HeroProgressCommentSpeaker
{
    Unrecognized,
    Aori,
    Hotaru
}
