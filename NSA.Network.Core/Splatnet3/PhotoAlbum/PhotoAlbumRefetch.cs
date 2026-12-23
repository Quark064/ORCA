using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.PhotoAlbum;

public class PhotoAlbumRefetch : GraphQuery
{
    public override string RequestHash => "572baf921fa87dfd63eb6d7a753062d2fc567d16523253ebf6678fe2886a22dd";
}

public class PhotoAlbumRefetchResponse : GraphQLResponse<PhotoAlbumData>
{
}
