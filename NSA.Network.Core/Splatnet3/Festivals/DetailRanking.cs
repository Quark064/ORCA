using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class DetailRanking : GraphQuery<DetailRankingVariables>
{
    public override string RequestHash => "2e1f603f6da371874a7473bb68418d9308f1fd2492e57fd2b7d9bbb80138f8c0";

    public required override DetailRankingVariables Variables { get; init; }
}

public class DetailRankingVariables
{
    [JsonPropertyName("festId")]
    public required string FestId { get; set; }
}

public class DetailRankingResponse : GraphQLResponse<DetailRankingData>
{
}

public class DetailRankingData
{
    [JsonPropertyName("fest")]
    public FestRankings? Fest { get; set; }
}

public class FestRankings
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("lang")]
    public string Lang { get; set; } = string.Empty;

    [JsonPropertyName("teams")]
    public List<FestRankingTeam> Teams { get; set; } = [];
}

public class FestRankingTeam : FestPlayerTeam
{
    [JsonPropertyName("result")]
    public FestTeamRankings? Result { get; set; }
}
