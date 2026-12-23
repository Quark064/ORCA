using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.PhotoAlbum;

public class Album
{
    [JsonPropertyName("items")]
    public NodeList<PhotoAlbumItem> Items { get; set; } = new();
}

public class PhotoAlbumItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("photo")]
    public Image Photo { get; set; } = new();

    [JsonPropertyName("thumbnail")]
    public Image Thumbnail { get; set; } = new();

    [JsonPropertyName("uploadedTime")]
    public string UploadedTime { get; set; } = string.Empty;
}
