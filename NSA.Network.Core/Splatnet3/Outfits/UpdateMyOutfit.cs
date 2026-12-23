using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Outfits;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Outfits;

public class UpdateMyOutfit : GraphQuery<UpdateMyOutfitVariables>
{
    public override string RequestHash => "b83ed5a9b58252c088d3aac7f28a34a59acfbaa61b187ee3eebfe8506aa720f9";

    public required override UpdateMyOutfitVariables Variables { get; init; }
}

public class UpdateMyOutfitVariables
{
    [JsonPropertyName("input")]
    public required UpdateOutfitInput Input { get; set; }
}

public class UpdateOutfitInput
{
    [JsonPropertyName("myOutfit")]
    public required UpdateMyOutfitInput MyOutfit { get; set; }
}

public class UpdateMyOutfitInput : MyOutfitInput
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class UpdateMyOutfitResponse : GraphQLResponse<UpdateMyOutfitData>
{
}

public class UpdateMyOutfitData
{
    [JsonPropertyName("updateMyOutfit")]
    public UpdateMyOutfitPayload UpdateMyOutfit { get; set; } = new();
}

public class UpdateMyOutfitPayload
{
    [JsonPropertyName("myOutfit")]
    public OutfitDetails MyOutfit { get; set; } = new();

    [JsonPropertyName("userErrors")]
    public List<UserErrorCode>? UserErrors { get; set; }
}
