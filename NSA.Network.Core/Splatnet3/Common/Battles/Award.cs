using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Battles;

public class ReplayAward
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
