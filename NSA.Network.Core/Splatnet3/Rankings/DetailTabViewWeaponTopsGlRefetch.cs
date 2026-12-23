using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Rankings;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Rankings;

public class DetailTabViewWeaponTopsGlRefetch : GraphQuery<DetailTabViewWeaponTopsGlRefetchVariables>
{
    public override string RequestHash => "a5237b76a33b7ee3eb79a2fe83f297e0e1324a3bf42bea9182ea49a5396bb053";

    public required override DetailTabViewWeaponTopsGlRefetchVariables Variables { get; init; }
}

public class DetailTabViewWeaponTopsGlRefetchVariables : WeaponTopsPageVariables
{
}

public class DetailTabViewWeaponTopsGlRefetchResponse : GraphQLResponse<DetailTabViewWeaponTopsGlRefetchData>
{
}

public class DetailTabViewWeaponTopsGlRefetchData
{
    [JsonPropertyName("node")]
    public WeaponTopsGlPage? Node { get; set; }
}

public class WeaponTopsGlPage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("weaponTopsGl")]
    public Connection<WeaponTopPlayer> WeaponTopsGl { get; set; } = new();
}
