using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Coop;

public class CoopResultSummary
{
    [JsonPropertyName("historyGroups")]
    public NodeList<CoopHistoryGroup> HistoryGroups { get; set; } = new();

    [JsonPropertyName("monthlyGear")]
    public MonthlyGear MonthlyGear { get; set; } = new();

    [JsonPropertyName("pointCard")]
    public CoopPointCard PointCard { get; set; } = new();

    [JsonPropertyName("regularAverageClearWave")]
    public double RegularAverageClearWave { get; set; }

    [JsonPropertyName("regularGrade")]
    public CoopGrade RegularGrade { get; set; } = new();

    [JsonPropertyName("regularGradePoint")]
    public int RegularGradePoint { get; set; }

    [JsonPropertyName("scale")]
    public CoopScale Scale { get; set; } = new();
}

public class CoopGrade
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class CoopScale
{
    [JsonPropertyName("bronze")]
    public int Bronze { get; set; }

    [JsonPropertyName("gold")]
    public int Gold { get; set; }

    [JsonPropertyName("silver")]
    public int Silver { get; set; }
}

public class CoopResult : CoopResultSummary
{
    [JsonPropertyName("historyGroupsOnlyFirst")]
    public NodeList<FirstCoopHistoryGroup> HistoryGroupsOnlyFirst { get; set; } = new();
}

public class CoopPointCard
{
    [JsonPropertyName("defeatBossCount")]
    public int DefeatBossCount { get; set; }

    [JsonPropertyName("deliverCount")]
    public int DeliverCount { get; set; }

    [JsonPropertyName("goldenDeliverCount")]
    public int GoldenDeliverCount { get; set; }

    [JsonPropertyName("limitedPoint")]
    public int? LimitedPoint { get; set; }

    [JsonPropertyName("playCount")]
    public int PlayCount { get; set; }

    [JsonPropertyName("regularPoint")]
    public int RegularPoint { get; set; }

    [JsonPropertyName("rescueCount")]
    public int RescueCount { get; set; }

    [JsonPropertyName("totalPoint")]
    public int TotalPoint { get; set; }
}
