using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Outfits;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Outfits;

public class CreateMyOutfit : GraphQuery<CreateMyOutfitVariables>
{
    public override string RequestHash => "b5257c5a3840cb01556750cbb56881d758534dfd91e9aec7c0232098fd767bb9";

    public required override CreateMyOutfitVariables Variables { get; init; }
}

public class CreateMyOutfitVariables
{
    [JsonPropertyName("input")]
    public required CreateOutfitInput Input { get; set; }

    [JsonPropertyName("connections")]
    public List<string> Connections { get; set; } = ["client:root:__connection_myOutfits_connection"];
}

public class CreateOutfitInput
{
    [JsonPropertyName("myOutfit")]
    public required MyOutfitInput MyOutfit { get; set; }
}

public class CreateMyOutfitResponse : GraphQLResponse<CreateMyOutfitData>
{
}

public class CreateMyOutfitData
{
    [JsonPropertyName("createMyOutfit")]
    public CreateMyOutfitPayload CreateMyOutfit { get; set; } = new();
}

public class CreateMyOutfitPayload
{
    [JsonPropertyName("myOutfit")]
    public CreatedOutfit MyOutfit { get; set; } = new();

    [JsonPropertyName("userErrors")]
    public List<UserErrorCode>? UserErrors { get; set; }
}

public class CreatedOutfit
{
    [JsonPropertyName("currentClothingGear")]
    public GearSummary CurrentClothingGear { get; set; } = new();

    [JsonPropertyName("currentHeadGear")]
    public GearSummary CurrentHeadGear { get; set; } = new();

    [JsonPropertyName("currentShoesGear")]
    public GearSummary CurrentShoesGear { get; set; } = new();

    [JsonPropertyName("currentWeapon")]
    public Weapon CurrentWeapon { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("index")]
    public int Index { get; set; }
}
