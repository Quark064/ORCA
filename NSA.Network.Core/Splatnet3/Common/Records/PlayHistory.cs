using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Records;

public class PlayHistory
{
    [JsonPropertyName("allBadges")]
    public List<BadgeDetails> AllBadges { get; set; } = [];

    [JsonPropertyName("badges")]
    public List<BadgeReference> Badges { get; set; } = [];

    [JsonPropertyName("bankaraMatchOpenPlayHistory")]
    public PlayHistoryTrophyRecord BankaraMatchOpenPlayHistory { get; set; } = new();

    [JsonPropertyName("currentTime")]
    public string CurrentTime { get; set; } = string.Empty;

    [JsonPropertyName("frequentlyUsedWeapons")]
    public List<WeaponSummary> FrequentlyUsedWeapons { get; set; } = [];

    [JsonPropertyName("gameStartTime")]
    public string GameStartTime { get; set; } = string.Empty;

    [JsonPropertyName("leagueMatchPlayHistory")]
    public PlayHistoryTrophyRecord LeagueMatchPlayHistory { get; set; } = new();

    [JsonPropertyName("maxBestNinePower")]
    public double? MaxBestNinePower { get; set; }

    [JsonPropertyName("maxBestNinePowerSeasonName")]
    public string? MaxBestNinePowerSeasonName { get; set; }

    [JsonPropertyName("maxBestNineRank")]
    public int? MaxBestNineRank { get; set; }

    [JsonPropertyName("maxBestNineRankSeasonName")]
    public string? MaxBestNineRankSeasonName { get; set; }

    [JsonPropertyName("maxWeaponPowerTotal")]
    public double? MaxWeaponPowerTotal { get; set; }

    [JsonPropertyName("paintPointTotal")]
    public long PaintPointTotal { get; set; }

    [JsonPropertyName("rank")]
    public int Rank { get; set; }

    [JsonPropertyName("recentBadges")]
    public List<BadgeDetails> RecentBadges { get; set; } = [];

    [JsonPropertyName("seasonHistories")]
    public Connection<SeasonHistory> SeasonHistories { get; set; } = new();

    [JsonPropertyName("udemae")]
    public string Udemae { get; set; } = string.Empty;

    [JsonPropertyName("udemaeMax")]
    public string UdemaeMax { get; set; } = string.Empty;

    [JsonPropertyName("weaponHistories")]
    public Connection<WeaponHistory> WeaponHistories { get; set; } = new();

    [JsonPropertyName("weaponPowerMeasureNum")]
    public int? WeaponPowerMeasureNum { get; set; }

    [JsonPropertyName("winCountTotal")]
    public int WinCountTotal { get; set; }

    [JsonPropertyName("xMatchMaxAr")]
    public XMatchMax XMatchMaxAr { get; set; } = new();

    [JsonPropertyName("xMatchMaxCl")]
    public XMatchMax XMatchMaxCl { get; set; } = new();

    [JsonPropertyName("xMatchMaxGl")]
    public XMatchMax XMatchMaxGl { get; set; } = new();

    [JsonPropertyName("xMatchMaxLf")]
    public XMatchMax XMatchMaxLf { get; set; } = new();

    [JsonPropertyName("xMatchRankAr")]
    public int? XMatchRankAr { get; set; }

    [JsonPropertyName("xMatchRankCl")]
    public int? XMatchRankCl { get; set; }

    [JsonPropertyName("xMatchRankGl")]
    public int? XMatchRankGl { get; set; }

    [JsonPropertyName("xMatchRankLf")]
    public int? XMatchRankLf { get; set; }
}

public class XMatchMax
{
    [JsonPropertyName("power")]
    public double? Power { get; set; }

    [JsonPropertyName("powerUpdateTime")]
    public string? PowerUpdateTime { get; set; }

    [JsonPropertyName("rank")]
    public int? Rank { get; set; }

    [JsonPropertyName("rankUpdateSeasonName")]
    public string? RankUpdateSeasonName { get; set; }
}

public class PlayHistoryTrophyRecord
{
    [JsonPropertyName("attend")]
    public int Attend { get; set; }

    [JsonPropertyName("bronze")]
    public int Bronze { get; set; }

    [JsonPropertyName("gold")]
    public int Gold { get; set; }

    [JsonPropertyName("silver")]
    public int Silver { get; set; }
}

public class SeasonHistory
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("bestNineHistory")]
    public BestNineSeasonHistory? BestNineHistory { get; set; }

    [JsonPropertyName("seasonName")]
    public string SeasonName { get; set; } = string.Empty;

    [JsonPropertyName("xMatchHistory")]
    public XMatchSeasonHistory? XMatchHistory { get; set; }
}

public class BestNine
{
    [JsonPropertyName("powerTotal")]
    public double PowerTotal { get; set; }

    [JsonPropertyName("weaponPowerOrders")]
    public NodeList<WeaponPowerOrder> WeaponPowerOrders { get; set; } = new();
}

public class BestNineSeasonHistory
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("bestNine")]
    public BestNine? BestNine { get; set; }

    [JsonPropertyName("bestNineRankingSeasonId")]
    public string BestNineRankingSeasonId { get; set; } = string.Empty;

    [JsonPropertyName("rank")]
    public int? Rank { get; set; }
}

public class XMatchSeasonHistory
{
    [JsonPropertyName("powerAr")]
    public double? PowerAr { get; set; }

    [JsonPropertyName("powerCl")]
    public double? PowerCl { get; set; }

    [JsonPropertyName("powerGl")]
    public double? PowerGl { get; set; }

    [JsonPropertyName("powerLf")]
    public double? PowerLf { get; set; }

    [JsonPropertyName("rankAr")]
    public int? RankAr { get; set; }

    [JsonPropertyName("rankCl")]
    public int? RankCl { get; set; }

    [JsonPropertyName("rankGl")]
    public int? RankGl { get; set; }

    [JsonPropertyName("rankLf")]
    public int? RankLf { get; set; }

    [JsonPropertyName("xRankingSeasonId")]
    public string XRankingSeasonId { get; set; } = string.Empty;
}
