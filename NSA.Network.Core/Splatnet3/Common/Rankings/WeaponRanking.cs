using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using NSA.Network.Core.Splatnet3.Common.Records;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Rankings;

public class WeaponRankingSeason
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("ranking")]
    public NodeList<WeaponRankingHolder> Ranking { get; set; } = new();
}

public class WeaponRankingSeasonDetails : WeaponRankingSeason
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("isCurrent")]
    public bool IsCurrent { get; set; }

    [JsonPropertyName("lastUpdateTime")]
    public string LastUpdateTime { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}

public class WeaponRankingHolder
{
    [JsonPropertyName("__isPlayer")]
    public string IsPlayer { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("bestNine")]
    public RankedBestNine BestNine { get; set; } = new();

    [JsonPropertyName("byname")]
    public string Byname { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("nameId")]
    public string NameId { get; set; } = string.Empty;

    [JsonPropertyName("nameplate")]
    public Nameplate Nameplate { get; set; } = new();

    [JsonPropertyName("rank")]
    public int Rank { get; set; }

    [JsonPropertyName("rankDiff")]
    public RankDiff? RankDiff { get; set; }
}

public class RankedBestNine : BestNine
{
    [JsonPropertyName("weaponPowerOrders9")]
    public NodeList<WeaponPowerOrder> WeaponPowerOrders9 { get; set; } = new();
}
