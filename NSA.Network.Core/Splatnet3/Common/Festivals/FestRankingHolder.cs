using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Festivals;

public class FestRankingHolder
{
    [JsonPropertyName("__isPlayer")]
    public string IsPlayer { get; set; } = string.Empty;

    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("byname")]
    public string Byname { get; set; } = string.Empty;

    [JsonPropertyName("festPower")]
    public double FestPower { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("nameId")]
    public string NameId { get; set; } = string.Empty;

    [JsonPropertyName("nameplate")]
    public Nameplate Nameplate { get; set; } = new();

    [JsonPropertyName("rank")]
    public int Rank { get; set; }

    [JsonPropertyName("weapon")]
    public RankingWeapon Weapon { get; set; } = new();
}
