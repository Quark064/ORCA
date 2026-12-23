using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Equipment;

public class SubWeapon
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class OutfitSubWeapon : SubWeapon
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;
}

public class RecordedSubWeapon : SubWeapon
{
    [JsonPropertyName("subWeaponId")]
    public int SubWeaponId { get; set; }
}
