using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Players;

public class Friend
{
    [JsonPropertyName("coopRule")]
    public string? CoopRule { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("isLocked")]
    public bool? IsLocked { get; set; }

    [JsonPropertyName("isVcEnabled")]
    public bool? IsVcEnabled { get; set; }

    [JsonPropertyName("nickname")]
    public string Nickname { get; set; } = string.Empty;

    [JsonPropertyName("onlineState")]
    public FriendOnlineState OnlineState { get; set; }

    [JsonPropertyName("playerName")]
    public string? PlayerName { get; set; }

    [JsonPropertyName("userIcon")]
    public SizedImage UserIcon { get; set; } = new();

    [JsonPropertyName("vsMode")]
    public VsMode? VsMode { get; set; }
}
