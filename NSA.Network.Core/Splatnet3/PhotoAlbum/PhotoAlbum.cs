using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.PhotoAlbum;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.PhotoAlbum;

public class PhotoAlbum : GraphQuery
{
    public override string RequestHash => "903bd1344473a7221867315d0d897ac36604f52064b62a9510a394f2e62fa9c8";
}

public class PhotoAlbumResponse : GraphQLResponse<PhotoAlbumData>
{
}

public class PhotoAlbumData
{
    [JsonPropertyName("photoAlbum")]
    public Album PhotoAlbum { get; set; } = new();
}
