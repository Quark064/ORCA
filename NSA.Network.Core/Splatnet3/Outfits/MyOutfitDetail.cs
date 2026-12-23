using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Outfits;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Outfits;

public class MyOutfitDetail : GraphQuery<MyOutfitDetailVariables>
{
    public override string RequestHash => "e2c9ea77f0469cb8109c54e93f3f35c930dfeb5b79cbf639397828a805ad9248";

    public required override MyOutfitDetailVariables Variables { get; init; }
}

public class MyOutfitDetailVariables
{
    [JsonPropertyName("myOutfitId")]
    public required string MyOutfitId { get; set; }
}

public class MyOutfitDetailResponse : GraphQLResponse<MyOutfitDetailData>
{
}

public class MyOutfitDetailData
{
    [JsonPropertyName("myOutfit")]
    public MyOutfit? MyOutfit { get; set; }
}
