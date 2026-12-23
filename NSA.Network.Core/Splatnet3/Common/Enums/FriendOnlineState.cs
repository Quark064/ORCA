using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Enums;

[JsonConverter(typeof(SplatnetEnumConverter<FriendOnlineState>))]
public enum FriendOnlineState
{
    Unrecognized,
    Offline,
    Online,
    VsModeMatching,
    CoopModeMatching,
    MiniGamePlaying,
    VsModeFighting,
    CoopModeFighting
}
