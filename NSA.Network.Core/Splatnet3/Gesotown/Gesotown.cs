using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Gesotown;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Gesotown;

public class Gesotown : GraphQuery
{
    public override string RequestHash => "d6f94d4c05a111957bcd65f8649d628b02bf32d81f26f1d5b56eaef438e55bab";
}

public class GesotownResponse : GraphQLResponse<GesotownData>
{
}

public class GesotownData
{
    [JsonPropertyName("gesotown")]
    public GesotownShop Gesotown { get; set; } = new();
}
