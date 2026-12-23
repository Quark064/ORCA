using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.PhotoAlbum;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.PhotoAlbum;

public class PhotoAlbum : GraphQuery
{
    public override string RequestHash => "62383a0595fab69bf49a2a6877bc47acc081bfa065cb2eae28aa881980bb30b2";
}

public class PhotoAlbumResponse : GraphQLResponse<PhotoAlbumData>
{
}

public class PhotoAlbumData
{
    [JsonPropertyName("photoAlbum")]
    public Album PhotoAlbum { get; set; } = new();
}
