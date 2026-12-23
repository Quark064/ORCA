using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class DetailTabViewWeaponTopsArRefetch : GraphQuery<DetailTabViewWeaponTopsArRefetchVariables>
{
    public override string RequestHash => "0d97601d58e0eba18ea83fcce9789e35e10413344ccda7f9bb83129a2d7949f4";

    public required override DetailTabViewWeaponTopsArRefetchVariables Variables { get; init; }
}

public class DetailTabViewWeaponTopsArRefetchVariables : WeaponTopsPageVariables
{
}

public class DetailTabViewWeaponTopsArRefetchResponse : GraphQLResponse<DetailTabViewWeaponTopsArRefetchData>
{
}

public class DetailTabViewWeaponTopsArRefetchData
{
    [JsonPropertyName("node")]
    public WeaponTopsArPage? Node { get; set; }
}

public class WeaponTopsArPage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("weaponTopsAr")]
    public Connection<WeaponTopPlayer> WeaponTopsAr { get; set; } = new();
}
