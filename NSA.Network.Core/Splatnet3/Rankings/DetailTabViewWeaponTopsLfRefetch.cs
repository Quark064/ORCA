using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class DetailTabViewWeaponTopsLfRefetch : GraphQuery<DetailTabViewWeaponTopsLfRefetchVariables>
{
    public override string RequestHash => "2d23e55747f5365466b9563a89acb21851894b384fdbd33c80f8ee192b3d825b";

    public required override DetailTabViewWeaponTopsLfRefetchVariables Variables { get; init; }
}

public class DetailTabViewWeaponTopsLfRefetchVariables : WeaponTopsPageVariables
{
}

public class DetailTabViewWeaponTopsLfRefetchResponse : GraphQLResponse<DetailTabViewWeaponTopsLfRefetchData>
{
}

public class DetailTabViewWeaponTopsLfRefetchData
{
    [JsonPropertyName("node")]
    public WeaponTopsLfPage? Node { get; set; }
}

public class WeaponTopsLfPage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("weaponTopsLf")]
    public Connection<WeaponTopPlayer> WeaponTopsLf { get; set; } = new();
}
