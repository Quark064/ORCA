using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Outfits;

public class MyOutfitCommonDataEquipments : GraphQuery
{
    public override string RequestHash => "45a4c343d973864f7bb9e9efac404182be1d48cf2181619505e9b7cd3b56a6e8";
}

public class MyOutfitCommonDataEquipmentsResponse : GraphQLResponse<MyOutfitCommonDataEquipmentsData>
{
}

public class MyOutfitCommonDataEquipmentsData
{
    [JsonPropertyName("clothingGears")]
    public NodeList<OutfitGear> ClothingGears { get; set; } = new();

    [JsonPropertyName("headGears")]
    public NodeList<OutfitGear> HeadGears { get; set; } = new();

    [JsonPropertyName("shoesGears")]
    public NodeList<OutfitGear> ShoesGears { get; set; } = new();

    [JsonPropertyName("weapons")]
    public NodeList<OutfitWeapon> Weapons { get; set; } = new();
}
