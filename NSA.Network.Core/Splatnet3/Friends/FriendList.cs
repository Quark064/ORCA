using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Friends;

public class FriendList : GraphQuery
{
    public override string RequestHash => "ea1297e9bb8e52404f52d89ac821e1d73b726ceef2fd9cc8d6b38ab253428fb3";
}

public class FriendListResponse : GraphQLResponse<FriendListData>
{
}

public class FriendListData
{
    [JsonPropertyName("currentFest")]
    public ActiveFest? CurrentFest { get; set; }

    [JsonPropertyName("friends")]
    public NodeList<Friend> Friends { get; set; } = new();
}
