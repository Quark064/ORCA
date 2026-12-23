using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class WeaponRankingDetailRankingRefetch : GraphQuery<WeaponRankingDetailRankingRefetchVariables>
{
    public override string RequestHash => "64ebddb0a5541bc97b1891f503c1e5b5caafae25554dbe5694bc624568701c42";

    public required override WeaponRankingDetailRankingRefetchVariables Variables { get; init; }
}

public class WeaponRankingDetailRankingRefetchVariables
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("page")]
    public int Page { get; set; } = 1;
}

public class WeaponRankingDetailRankingRefetchResponse : GraphQLResponse<WeaponRankingDetailRankingRefetchData>
{
}

public class WeaponRankingDetailRankingRefetchData
{
    [JsonPropertyName("node")]
    public WeaponRankingSeason? Node { get; set; }
}
