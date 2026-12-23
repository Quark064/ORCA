using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Records;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class WeaponRankingPastSeasonRankingsPagination : GraphQuery<CursorPaginationVariables>
{
    public override string RequestHash => "24b6799f488be053a7983240c59b992aee949d881e70549c496df9cc4c1b82cf";

    public required override CursorPaginationVariables Variables { get; init; }
}

public class WeaponRankingPastSeasonRankingsPaginationResponse : GraphQLResponse<WeaponRankingPastSeasonRankingsPaginationData>
{
}

public class WeaponRankingPastSeasonRankingsPaginationData
{
    [JsonPropertyName("bestNineRanking")]
    public BestNineRankingPastSeasons BestNineRanking { get; set; } = new();
}

public class BestNineRankingPastSeasons
{
    [JsonPropertyName("pastSeasons")]
    public Connection<PastBestNineRankingSeason> PastSeasons { get; set; } = new();
}
