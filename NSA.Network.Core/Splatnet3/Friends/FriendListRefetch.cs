using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Friends;

public class FriendListRefetch : GraphQuery
{
    public override string RequestHash => "411b3fa70a9e0ff083d004b06cc6fad2638a1a24326cbd1fb111e7c72a529931";
}

public class FriendListRefetchResponse : GraphQLResponse<FriendListData>
{
}
