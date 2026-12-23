using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Events;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Battles;

public class BankaraBattleGroup
{
    [JsonPropertyName("bankaraMatchChallenge")]
    public BankaraMatchChallenge? BankaraMatchChallenge { get; set; }

    [JsonPropertyName("historyDetails")]
    public NodeList<BankaraBattle> HistoryDetails { get; set; } = new();
}

public class FirstBattleGroup
{
    [JsonPropertyName("historyDetails")]
    public NodeList<FirstBattle> HistoryDetails { get; set; } = new();
}

public class EventBattleGroup
{
    [JsonPropertyName("historyDetails")]
    public NodeList<RankedBattle> HistoryDetails { get; set; } = new();

    [JsonPropertyName("leagueMatchHistoryGroup")]
    public LeagueMatchHistoryGroup LeagueMatchHistoryGroup { get; set; } = new();
}

public class LatestBattleGroup
{
    [JsonPropertyName("historyDetails")]
    public NodeList<LatestBattle> HistoryDetails { get; set; } = new();
}

public class RegularBattleGroup
{
    [JsonPropertyName("historyDetails")]
    public NodeList<RegularBattle> HistoryDetails { get; set; } = new();
}

public class XBattleGroup
{
    [JsonPropertyName("historyDetails")]
    public NodeList<RankedBattle> HistoryDetails { get; set; } = new();

    [JsonPropertyName("xMatchMeasurement")]
    public XMatchMeasurement? XMatchMeasurement { get; set; }
}

public class PrivateBattleGroup
{
    [JsonPropertyName("historyDetails")]
    public NodeList<PrivateBattle> HistoryDetails { get; set; } = new();
}

public class BankaraMatchChallenge
{
    [JsonPropertyName("earnedUdemaePoint")]
    public int EarnedUdemaePoint { get; set; }

    [JsonPropertyName("isPromo")]
    public bool IsPromo { get; set; }

    [JsonPropertyName("isUdemaeUp")]
    public bool IsUdemaeUp { get; set; }

    [JsonPropertyName("loseCount")]
    public int LoseCount { get; set; }

    [JsonPropertyName("maxLoseCount")]
    public int MaxLoseCount { get; set; }

    [JsonPropertyName("maxWinCount")]
    public int MaxWinCount { get; set; }

    [JsonPropertyName("state")]
    public BankaraMatchChallengeState State { get; set; }

    [JsonPropertyName("udemaeAfter")]
    public string UdemaeAfter { get; set; } = string.Empty;

    [JsonPropertyName("winCount")]
    public int WinCount { get; set; }
}

public class XMatchMeasurement
{
    [JsonPropertyName("isInitial")]
    public bool IsInitial { get; set; }

    [JsonPropertyName("loseCount")]
    public int LoseCount { get; set; }

    [JsonPropertyName("maxInitialBattleCount")]
    public int MaxInitialBattleCount { get; set; }

    [JsonPropertyName("maxLoseCount")]
    public int MaxLoseCount { get; set; }

    [JsonPropertyName("maxWinCount")]
    public int MaxWinCount { get; set; }

    [JsonPropertyName("state")]
    public XMatchMeasurementState State { get; set; }

    [JsonPropertyName("vsRule")]
    public VsRule VsRule { get; set; } = new();

    [JsonPropertyName("winCount")]
    public int WinCount { get; set; }

    [JsonPropertyName("xPowerAfter")]
    public double? XPowerAfter { get; set; }
}
