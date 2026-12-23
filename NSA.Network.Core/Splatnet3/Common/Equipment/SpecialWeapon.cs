using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Equipment;

public class MaskedSpecialWeapon
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("maskingImage")]
    public MaskingImage MaskingImage { get; set; } = new();
}

public class SpecialWeapon
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class OutfitSpecialWeapon : SpecialWeapon
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;
}

public class RecordedSpecialWeapon : SpecialWeapon
{
    [JsonPropertyName("specialWeaponId")]
    public int SpecialWeaponId { get; set; }
}
