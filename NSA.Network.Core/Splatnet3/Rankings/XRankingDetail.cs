using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class XRankingDetail : GraphQuery<XRankingDetailVariables>
{
    public override string RequestHash => "90932ee3357eadab30eb11e9d6b4fe52d6b35fde91b5c6fd92ba4d6159ea1cb7";

    public required override XRankingDetailVariables Variables { get; init; }
}

public class XRankingDetailVariables
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class XRankingDetailResponse : GraphQLResponse<XRankingDetailData>
{
}

public class XRankingDetailData
{
    [JsonPropertyName("weaponCategories")]
    public NodeList<WeaponCategory> WeaponCategories { get; set; } = new();

    [JsonPropertyName("xRanking")]
    public XRankingSeasonDetails? XRanking { get; set; }
}

public class WeaponCategory
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
