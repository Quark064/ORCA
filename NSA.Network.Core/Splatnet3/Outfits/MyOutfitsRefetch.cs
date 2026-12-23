using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Outfits;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Outfits;

public class MyOutfitsRefetch : GraphQuery<MyOutfitsRefetchVariables>
{
    public override string RequestHash => "565bc1f16c0a5088d41b203775987c70756296747ba905c3e1c0ce8f3f27f925";

    public override MyOutfitsRefetchVariables Variables { get; init; } = new();
}

public class MyOutfitsRefetchVariables
{
    [JsonPropertyName("cursor")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Cursor { get; set; }

    [JsonPropertyName("fetchEquipments")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public bool? FetchEquipments { get; set; } = true;

    [JsonPropertyName("first")]
    public int First { get; set; } = 5;
}

public class MyOutfitsRefetchResponse : GraphQLResponse<MyOutfitsRefetchData>
{
}

public class MyOutfitsRefetchData
{
    [JsonPropertyName("currentPlayer")]
    public PlayerEquipment CurrentPlayer { get; set; } = new();

    [JsonPropertyName("myOutfits")]
    public Connection<MyOutfit> MyOutfits { get; set; } = new();

    [JsonPropertyName("clothingGears")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NodeList<OutfitGear>? ClothingGears { get; set; }

    [JsonPropertyName("headGears")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NodeList<OutfitGear>? HeadGears { get; set; }

    [JsonPropertyName("shoesGears")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NodeList<OutfitGear>? ShoesGears { get; set; }

    [JsonPropertyName("weapons")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public NodeList<OutfitWeapon>? Weapons { get; set; }
}
