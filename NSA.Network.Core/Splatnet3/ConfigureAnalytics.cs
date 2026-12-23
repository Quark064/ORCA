using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3;

public class ConfigureAnalytics : GraphQuery
{
    public override string RequestHash => "2a9302bdd09a13f8b344642d4ed483b9464f20889ac17401e993dfa5c2bb3607";
}

public class ConfigureAnalyticsResponse : GraphQLResponse<ConfigureAnalyticsData>
{
}

public class ConfigureAnalyticsData
{
    [JsonPropertyName("playHistory")]
    public AnalyticsPlayHistory PlayHistory { get; set; } = new();
}

public class AnalyticsPlayHistory
{
    [JsonPropertyName("battleNumTotal")]
    public int BattleNumTotal { get; set; }

    [JsonPropertyName("gameStartTime")]
    public string GameStartTime { get; set; } = string.Empty;

    [JsonPropertyName("paintPointTotal")]
    public long PaintPointTotal { get; set; }

    [JsonPropertyName("udemaeMax")]
    public string UdemaeMax { get; set; } = string.Empty;

    [JsonPropertyName("xMatchMaxAr")]
    public XMatchRank XMatchMaxAr { get; set; } = new();

    [JsonPropertyName("xMatchMaxCl")]
    public XMatchRank XMatchMaxCl { get; set; } = new();

    [JsonPropertyName("xMatchMaxGl")]
    public XMatchRank XMatchMaxGl { get; set; } = new();

    [JsonPropertyName("xMatchMaxLf")]
    public XMatchRank XMatchMaxLf { get; set; } = new();
}

public class XMatchRank
{
    [JsonPropertyName("rank")]
    public int? Rank { get; set; }
}
