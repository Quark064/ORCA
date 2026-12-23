using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Battles;

public class BattleHistory<TGroup, TSummary> where TSummary : BattleSummary, new()
{
    [JsonPropertyName("historyGroups")]
    public NodeList<TGroup> HistoryGroups { get; set; } = new();

    [JsonPropertyName("historyGroupsOnlyFirst")]
    public NodeList<FirstBattleGroup> HistoryGroupsOnlyFirst { get; set; } = new();

    [JsonPropertyName("summary")]
    public TSummary Summary { get; set; } = new();
}

public class BankaraBattleHistory : BattleHistory<BankaraBattleGroup, BattleSummary>
{
}

public class EventBattleHistory : BattleHistory<EventBattleGroup, BattleSummary>
{
}

public class LatestBattleHistory : BattleHistory<LatestBattleGroup, BattleSummary>
{
}

public class RegularBattleHistory : BattleHistory<RegularBattleGroup, BattleSummary>
{
}

public class XBattleHistory : BattleHistory<XBattleGroup, XBattleSummary>
{
}

public class PrivateBattleHistory : BattleHistory<PrivateBattleGroup, BattleSummary>
{
}

public class BattleSummary
{
    [JsonPropertyName("assistAverage")]
    public double AssistAverage { get; set; }

    [JsonPropertyName("deathAverage")]
    public double DeathAverage { get; set; }

    [JsonPropertyName("killAverage")]
    public double KillAverage { get; set; }

    [JsonPropertyName("lose")]
    public int Lose { get; set; }

    [JsonPropertyName("perUnitTimeMinute")]
    public double PerUnitTimeMinute { get; set; }

    [JsonPropertyName("specialAverage")]
    public double SpecialAverage { get; set; }

    [JsonPropertyName("win")]
    public int Win { get; set; }
}

public class XBattleSummary : BattleSummary
{
    [JsonPropertyName("xPowerAr")]
    public XPower? XPowerAr { get; set; }

    [JsonPropertyName("xPowerCl")]
    public XPower? XPowerCl { get; set; }

    [JsonPropertyName("xPowerGl")]
    public XPower? XPowerGl { get; set; }

    [JsonPropertyName("xPowerLf")]
    public XPower? XPowerLf { get; set; }
}

public class XPower
{
    [JsonPropertyName("lastXPower")]
    public double? LastXPower { get; set; }
}
