using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Rankings;

public class RankedPlayer
{
    [JsonPropertyName("__isPlayer")]
    public string IsPlayer { get; set; } = string.Empty;

    [JsonPropertyName("byname")]
    public string Byname { get; set; } = string.Empty;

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

    [JsonPropertyName("weaponTop")]
    public bool? WeaponTop { get; set; }

    [JsonPropertyName("xPower")]
    public double XPower { get; set; }
}

public class XRankingSeasonReference
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class XRankingSeasonDetails : XRankingSeasonReference
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("isCurrent")]
    public bool IsCurrent { get; set; }

    [JsonPropertyName("lastUpdateTime")]
    public string LastUpdateTime { get; set; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;

    [JsonPropertyName("weaponTopsAr")]
    public Connection<WeaponTopPlayer> WeaponTopsAr { get; set; } = new();

    [JsonPropertyName("weaponTopsCl")]
    public Connection<WeaponTopPlayer> WeaponTopsCl { get; set; } = new();

    [JsonPropertyName("weaponTopsGl")]
    public Connection<WeaponTopPlayer> WeaponTopsGl { get; set; } = new();

    [JsonPropertyName("weaponTopsLf")]
    public Connection<WeaponTopPlayer> WeaponTopsLf { get; set; } = new();

    [JsonPropertyName("xRankingAr")]
    public Connection<XRankingHolder> XRankingAr { get; set; } = new();

    [JsonPropertyName("xRankingCl")]
    public Connection<XRankingHolder> XRankingCl { get; set; } = new();

    [JsonPropertyName("xRankingGl")]
    public Connection<XRankingHolder> XRankingGl { get; set; } = new();

    [JsonPropertyName("xRankingLf")]
    public Connection<XRankingHolder> XRankingLf { get; set; } = new();
}

public class CurrentXRankingSeason : XRankingSeasonReference
{
    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("isCurrent")]
    public bool IsCurrent { get; set; }

    [JsonPropertyName("lastUpdateTime")]
    public string LastUpdateTime { get; set; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;

    [JsonPropertyName("xRankingAr")]
    public NodeList<XRankingLeader> XRankingAr { get; set; } = new();

    [JsonPropertyName("xRankingCl")]
    public NodeList<XRankingLeader> XRankingCl { get; set; } = new();

    [JsonPropertyName("xRankingGl")]
    public NodeList<XRankingLeader> XRankingGl { get; set; } = new();

    [JsonPropertyName("xRankingLf")]
    public NodeList<XRankingLeader> XRankingLf { get; set; } = new();
}

public class PastXRankingSeason : XRankingSeasonReference
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;
}

public class WeaponTopPlayer : RankedPlayer
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("weapon")]
    public RankingWeaponDetails Weapon { get; set; } = new();
}

public class XRankingHolder : RankedPlayer
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("rankDiff")]
    public RankDiff? RankDiff { get; set; }

    [JsonPropertyName("weapon")]
    public RankingWeapon Weapon { get; set; } = new();
}

public class XRankingLeader : RankedPlayer
{
    [JsonPropertyName("weapon")]
    public RankingWeapon Weapon { get; set; } = new();
}

public class XRankingPastSeasons
{
    [JsonPropertyName("pastSeasons")]
    public Connection<PastXRankingSeason> PastSeasons { get; set; } = new();
}

public class XRankingBoard : XRankingPastSeasons
{
    [JsonPropertyName("currentSeason")]
    public CurrentXRankingSeason CurrentSeason { get; set; } = new();

    [JsonPropertyName("player")]
    public XRankingPlayer? Player { get; set; }

    [JsonPropertyName("region")]
    public XRankingRegion Region { get; set; }
}

public class XRankingPlayer
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("statsAr")]
    public XRankingPlayerStats? StatsAr { get; set; }

    [JsonPropertyName("statsCl")]
    public XRankingPlayerStats? StatsCl { get; set; }

    [JsonPropertyName("statsGl")]
    public XRankingPlayerStats? StatsGl { get; set; }

    [JsonPropertyName("statsLf")]
    public XRankingPlayerStats? StatsLf { get; set; }

    [JsonPropertyName("userIcon")]
    public Image? UserIcon { get; set; }
}

public class XRankingPlayerStats
{
    [JsonPropertyName("lastXPower")]
    public double? LastXPower { get; set; }

    [JsonPropertyName("weapon")]
    public WeaponSummary? Weapon { get; set; }
}
