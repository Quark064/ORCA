using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class DetailTabViewWeaponTopsClRefetch : GraphQuery<DetailTabViewWeaponTopsClRefetchVariables>
{
    public override string RequestHash => "42baca97f8038f51ffedc9bf837e820797d31c80cf4bac9b5b400fddb37ff3e1";

    public required override DetailTabViewWeaponTopsClRefetchVariables Variables { get; init; }
}

public class DetailTabViewWeaponTopsClRefetchVariables : WeaponTopsPageVariables
{
}

public class DetailTabViewWeaponTopsClRefetchResponse : GraphQLResponse<DetailTabViewWeaponTopsClRefetchData>
{
}

public class DetailTabViewWeaponTopsClRefetchData
{
    [JsonPropertyName("node")]
    public WeaponTopsClPage? Node { get; set; }
}

public class WeaponTopsClPage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("weaponTopsCl")]
    public Connection<WeaponTopPlayer> WeaponTopsCl { get; set; } = new();
}
