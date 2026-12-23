using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Gesotown;

public class GesotownShop
{
    [JsonPropertyName("limitedGears")]
    public List<SaleGear> LimitedGears { get; set; } = [];

    [JsonPropertyName("pickupBrand")]
    public PickupBrand PickupBrand { get; set; } = new();
}

public class SaleGear : SaleGearReference
{
    [JsonPropertyName("gear")]
    public ShopGear Gear { get; set; } = new();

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

public class SaleGearReference
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class PickupBrand
{
    [JsonPropertyName("brand")]
    public FeaturedBrand Brand { get; set; } = new();

    [JsonPropertyName("brandGears")]
    public List<SaleGear> BrandGears { get; set; } = [];

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("nextBrand")]
    public Brand NextBrand { get; set; } = new();

    [JsonPropertyName("saleEndTime")]
    public string SaleEndTime { get; set; } = string.Empty;
}
