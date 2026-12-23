using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Players;

public class BackgroundReward
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();
}

public class NameplateBackground
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("textColor")]
    public Color TextColor { get; set; } = new();
}

public class Nameplate
{
    [JsonPropertyName("background")]
    public NameplateBackground Background { get; set; } = new();

    [JsonPropertyName("badges")]
    public List<Badge?> Badges { get; set; } = [];
}

public class Badge
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();
}

public class BadgeDetails : Badge
{
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}

public class BadgeReference
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}
