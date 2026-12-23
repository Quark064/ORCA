using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.PhotoAlbum;

public class PhotoAlbumRefetch : GraphQuery
{
    public override string RequestHash => "0819c222d0b68fbcc7706f60b98e797da7d1fce637b45b3bdadca1ccdb692c86";
}

public class PhotoAlbumRefetchResponse : GraphQLResponse<PhotoAlbumData>
{
}
