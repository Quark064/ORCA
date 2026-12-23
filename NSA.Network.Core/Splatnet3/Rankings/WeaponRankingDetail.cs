using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class WeaponRankingDetail : GraphQuery<WeaponRankingDetailVariables>
{
    public override string RequestHash => "a9c97b7c1a9f73e30f51935a2562b48b1f47cc0bf008996473b632b9d2c62cc9";

    public required override WeaponRankingDetailVariables Variables { get; init; }
}

public class WeaponRankingDetailVariables
{
    [JsonPropertyName("rankingSeasonId")]
    public required string RankingSeasonId { get; set; }
}

public class WeaponRankingDetailResponse : GraphQLResponse<WeaponRankingDetailData>
{
}

public class WeaponRankingDetailData
{
    [JsonPropertyName("node")]
    public WeaponRankingSeasonDetails? Node { get; set; }
}
