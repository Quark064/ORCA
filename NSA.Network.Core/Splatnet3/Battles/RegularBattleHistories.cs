using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class RegularBattleHistories : GraphQuery
{
    public override string RequestHash => "2fe6ea7a2de1d6a888b7bd3dbeb6acc8e3246f055ca39b80c4531bbcd0727bba";
}

public class RegularBattleHistoriesResponse : GraphQLResponse<RegularBattleHistoriesData>
{
}

public class RegularBattleHistoriesData
{
    [JsonPropertyName("regularBattleHistories")]
    public RegularBattleHistory RegularBattleHistories { get; set; } = new();
}
