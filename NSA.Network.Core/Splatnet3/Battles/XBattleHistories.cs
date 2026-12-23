using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class XBattleHistories : GraphQuery
{
    public override string RequestHash => "eb5996a12705c2e94813a62e05c0dc419aad2811b8d49d53e5732290105559cb";
}

public class XBattleHistoriesResponse : GraphQLResponse<XBattleHistoriesData>
{
}

public class XBattleHistoriesData
{
    [JsonPropertyName("xBattleHistories")]
    public XBattleHistory XBattleHistories { get; set; } = new();
}
