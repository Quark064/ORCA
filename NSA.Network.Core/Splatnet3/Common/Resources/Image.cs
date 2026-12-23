using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Resources;

public class Image
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

public class SizedImage
{
    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("width")]
    public int Width { get; set; }
}

public class MaskingImage
{
    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("maskImageUrl")]
    public string MaskImageUrl { get; set; } = string.Empty;

    [JsonPropertyName("overlayImageUrl")]
    public string OverlayImageUrl { get; set; } = string.Empty;

    [JsonPropertyName("width")]
    public int Width { get; set; }
}

public class DownloadImage
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("variant")]
    public string Variant { get; set; } = string.Empty;
}

public class RewardImage
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}
