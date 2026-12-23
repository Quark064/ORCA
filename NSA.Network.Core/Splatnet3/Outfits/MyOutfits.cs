using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Outfits;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Outfits;

public class MyOutfits : GraphQuery
{
    public override string RequestHash => "5b32bb88c47222522d2bc3643b92759644f890a70189a0884ea2d456a8989342";
}

public class MyOutfitsResponse : GraphQLResponse<MyOutfitsData>
{
}

public class MyOutfitsData
{
    [JsonPropertyName("currentPlayer")]
    public PlayerEquipment CurrentPlayer { get; set; } = new();

    [JsonPropertyName("myOutfits")]
    public Connection<MyOutfit> MyOutfits { get; set; } = new();
}
