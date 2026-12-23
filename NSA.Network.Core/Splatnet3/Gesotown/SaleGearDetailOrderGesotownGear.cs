using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.Gesotown;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Gesotown;

public class SaleGearDetailOrderGesotownGear : GraphQuery<SaleGearDetailOrderGesotownGearVariables>
{
    public override string RequestHash => "bb716c3be6e85331741d7e2f9b36a6c0de92ca1b8382418744c1540fec7c8f57";

    public required override SaleGearDetailOrderGesotownGearVariables Variables { get; init; }
}

public class SaleGearDetailOrderGesotownGearVariables
{
    [JsonPropertyName("input")]
    public required OrderGearInput Input { get; set; }
}

public class OrderGearInput
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("isForceOrder")]
    public bool IsForceOrder { get; set; }
}

public class SaleGearDetailOrderGesotownGearResponse : GraphQLResponse<SaleGearDetailOrderGesotownGearData>
{
}

public class SaleGearDetailOrderGesotownGearData
{
    [JsonPropertyName("orderGesotownGear")]
    public OrderGesotownGearPayload OrderGesotownGear { get; set; } = new();
}

public class OrderedGear
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("additionalGearPowers")]
    public List<GearPower> AdditionalGearPowers { get; set; } = [];

    [JsonPropertyName("brand")]
    public ShopBrand Brand { get; set; } = new();

    [JsonPropertyName("clothingGearId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ClothingGearId { get; set; }

    [JsonPropertyName("headGearId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? HeadGearId { get; set; }

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("primaryGearPower")]
    public OrderedGearPower PrimaryGearPower { get; set; } = new();

    [JsonPropertyName("shoesGearId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ShoesGearId { get; set; }
}

public class OrderedGearPower : GearPower
{
    [JsonPropertyName("gearPowerId")]
    public int GearPowerId { get; set; }
}

public class OrderedSaleGear : SaleGearReference
{
    [JsonPropertyName("gear")]
    public OrderedGear Gear { get; set; } = new();

    [JsonPropertyName("isAlreadyOrdered")]
    public bool IsAlreadyOrdered { get; set; }

    [JsonPropertyName("nextGear")]
    public SaleGearReference? NextGear { get; set; }

    [JsonPropertyName("ownedGear")]
    public OwnedGear? OwnedGear { get; set; }

    [JsonPropertyName("previousGear")]
    public SaleGearReference? PreviousGear { get; set; }

    [JsonPropertyName("price")]
    public int Price { get; set; }

    [JsonPropertyName("saleEndTime")]
    public string SaleEndTime { get; set; } = string.Empty;
}

public class OrderGesotownGearPayload
{
    [JsonPropertyName("gesotownGear")]
    public OrderedSaleGear GesotownGear { get; set; } = new();

    [JsonPropertyName("previousOrderedGear")]
    public SaleGear? PreviousOrderedGear { get; set; }

    [JsonPropertyName("userErrors")]
    public List<UserErrorCode>? UserErrors { get; set; }
}
