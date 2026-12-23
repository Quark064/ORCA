using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class PagerUpdateBattleHistoriesByVsMode : GraphQuery<PagerUpdateBattleHistoriesByVsModeVariables>
{
    public override string RequestHash => "ac6561ff575363efcc9b876cf179929203dab17d3f25ab293a1123f4637e1dc7";

    public override PagerUpdateBattleHistoriesByVsModeVariables Variables { get; init; } = new();
}

public class PagerUpdateBattleHistoriesByVsModeVariables
{
    [JsonPropertyName("isBankara")]
    public bool IsBankara { get; set; }

    [JsonPropertyName("isEvent")]
    public bool IsEvent { get; set; }

    [JsonPropertyName("isPrivate")]
    public bool IsPrivate { get; set; }

    [JsonPropertyName("isRegular")]
    public bool IsRegular { get; set; }

    [JsonPropertyName("isXBattle")]
    public bool IsXBattle { get; set; }
}

public class PagerUpdateBattleHistoriesByVsModeResponse : GraphQLResponse<PagerUpdateBattleHistoriesByVsModeData>
{
}

public class PagerUpdateBattleHistoriesByVsModeData
{
    [JsonPropertyName("currentFest")]
    public ActiveFest? CurrentFest { get; set; }

    [JsonPropertyName("latestBattleHistories")]
    public LatestBattleHistory LatestBattleHistories { get; set; } = new();

    [JsonPropertyName("regularBattleHistories")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RegularBattleHistory? RegularBattleHistories { get; set; }

    [JsonPropertyName("bankaraBattleHistories")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public BankaraBattleHistory? BankaraBattleHistories { get; set; }

    [JsonPropertyName("xBattleHistories")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public XBattleHistory? XBattleHistories { get; set; }

    [JsonPropertyName("eventBattleHistories")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public EventBattleHistory? EventBattleHistories { get; set; }

    [JsonPropertyName("privateBattleHistories")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public PrivateBattleHistory? PrivateBattleHistories { get; set; }
}
