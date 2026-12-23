using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Gesotown;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Gesotown;

public class SaleGearDetail : GraphQuery<SaleGearDetailVariables>
{
    public override string RequestHash => "b42e70a6873aa716d089f2c5ea219083d30f0fff6ed15b8f5630c01ef7a32015";

    public required override SaleGearDetailVariables Variables { get; init; }
}

public class SaleGearDetailVariables
{
    [JsonPropertyName("saleGearId")]
    public required string SaleGearId { get; set; }
}

public class SaleGearDetailResponse : GraphQLResponse<SaleGearDetailData>
{
}

public class SaleGearDetailData
{
    [JsonPropertyName("saleGear")]
    public SaleGearDetails? SaleGear { get; set; }
}

public class SaleGearDetails : SaleGear
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;
}
