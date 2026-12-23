using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class BankaraBattleHistories : GraphQuery
{
    public override string RequestHash => "9863ea4744730743268e2940396e21b891104ed40e2286789f05100b45a0b0fd";
}

public class BankaraBattleHistoriesResponse : GraphQLResponse<BankaraBattleHistoriesData>
{
}

public class BankaraBattleHistoriesData
{
    [JsonPropertyName("bankaraBattleHistories")]
    public BankaraBattleHistory BankaraBattleHistories { get; set; } = new();
}
