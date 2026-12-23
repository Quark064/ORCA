using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class RankingHoldersFestTeamRankingHoldersPagination : GraphQuery<RankingHoldersFestTeamRankingHoldersPaginationVariables>
{
    public override string RequestHash => "34460535ce2b699ed0617d67e22a7e3290fd30041559bf6f05d408d06f1c9938";

    public required override RankingHoldersFestTeamRankingHoldersPaginationVariables Variables { get; init; }
}

public class RankingHoldersFestTeamRankingHoldersPaginationVariables
{
    [JsonPropertyName("cursor")]
    public required string Cursor { get; set; }

    [JsonPropertyName("first")]
    public int First { get; set; } = 25;

    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class RankingHoldersFestTeamRankingHoldersPaginationResponse : GraphQLResponse<RankingHoldersFestTeamRankingHoldersPaginationData>
{
}

public class RankingHoldersFestTeamRankingHoldersPaginationData
{
    [JsonPropertyName("node")]
    public FestTeamRankingPage? Node { get; set; }
}

public class FestTeamRankingPage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("color")]
    public Color Color { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("result")]
    public FestTeamRankings? Result { get; set; }

    [JsonPropertyName("teamName")]
    public string TeamName { get; set; } = string.Empty;
}
