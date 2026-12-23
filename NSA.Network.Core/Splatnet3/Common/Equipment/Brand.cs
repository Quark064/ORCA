using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Equipment;

public class ShopBrand : Brand
{
    [JsonPropertyName("usualGearPower")]
    public ShopGearPower UsualGearPower { get; set; } = new();
}

public class FeaturedBrand
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("usualGearPower")]
    public ShopGearPower UsualGearPower { get; set; } = new();
}

public class Brand
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class OutfitBrand : Brand
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;
}
