using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using NSA.Network.Core.Splatnet3.Common.Rankings;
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

    [JsonPropertyName("paintPointTotal")]
    public long PaintPointTotal { get; set; }

    [JsonPropertyName("rank")]
    public int Rank { get; set; }

    [JsonPropertyName("recentBadges")]
    public List<BadgeDetails> RecentBadges { get; set; } = [];

    [JsonPropertyName("udemae")]
    public string Udemae { get; set; } = string.Empty;

    [JsonPropertyName("udemaeMax")]
    public string UdemaeMax { get; set; } = string.Empty;

    [JsonPropertyName("weaponHistory")]
    public NodeList<WeaponHistory> WeaponHistory { get; set; } = new();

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

    [JsonPropertyName("xMatchSeasonHistory")]
    public EdgeList<XMatchSeasonHistory> XMatchSeasonHistory { get; set; } = new();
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

    [JsonPropertyName("xRankingSeason")]
    public XRankingSeasonReference XRankingSeason { get; set; } = new();
}
