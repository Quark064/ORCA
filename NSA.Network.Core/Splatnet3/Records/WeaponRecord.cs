using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Records;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Records;

public class WeaponRecord : GraphQuery
{
    public override string RequestHash => "a329d22727dbec795dcfa1fa93804756a62542dc0a96dfb94c0f710068a2eb38";
}

public class WeaponRecordResponse : GraphQLResponse<WeaponRecordData>
{
}

public class WeaponRecordData : WeaponRecordsRefetchData
{
    [JsonPropertyName("allWeapons")]
    public NodeList<CollectionWeapon> AllWeapons { get; set; } = new();

    [JsonPropertyName("bestNineRanking")]
    public BestNineRanking BestNineRanking { get; set; } = new();

    [JsonPropertyName("ownedWeapons")]
    public NodeList<OwnedWeapon> OwnedWeapons { get; set; } = new();

    [JsonPropertyName("playHistory")]
    public WeaponPlayHistory PlayHistory { get; set; } = new();

    [JsonPropertyName("specialWeapons")]
    public NodeList<RecordedSpecialWeapon> SpecialWeapons { get; set; } = new();

    [JsonPropertyName("subWeapons")]
    public NodeList<RecordedSubWeapon> SubWeapons { get; set; } = new();

    [JsonPropertyName("weaponCategories")]
    public NodeList<RecordedWeaponCategory> WeaponCategories { get; set; } = new();
}

public class WeaponPlayHistory
{
    [JsonPropertyName("maxWeaponPowerTotal")]
    public double? MaxWeaponPowerTotal { get; set; }
}

public class BestNineRanking
{
    [JsonPropertyName("currentPlayer")]
    public BestNineRankingPlayer CurrentPlayer { get; set; } = new();

    [JsonPropertyName("currentSeason")]
    public CurrentBestNineRankingSeason CurrentSeason { get; set; } = new();

    [JsonPropertyName("pastSeasons")]
    public Connection<PastBestNineRankingSeason> PastSeasons { get; set; } = new();
}

public class BestNineRankingPlayer
{
    [JsonPropertyName("bestNine")]
    public BestNine? BestNine { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("userIcon")]
    public Image UserIcon { get; set; } = new();
}

public class BestNineRankingSeason
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}

public class CurrentBestNineRankingSeason : BestNineRankingSeason
{
    [JsonPropertyName("isCurrent")]
    public bool IsCurrent { get; set; }

    [JsonPropertyName("lastUpdateTime")]
    public string LastUpdateTime { get; set; } = string.Empty;

    [JsonPropertyName("ranking")]
    public NodeList<BestNineRankingHolder> Ranking { get; set; } = new();
}

public class PastBestNineRankingSeason : BestNineRankingSeason
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;
}

public class BestNineRankingHolder
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}
