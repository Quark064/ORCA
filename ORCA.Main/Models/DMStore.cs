using System.Text.Json.Serialization;

namespace ORCA.Main.Models;

public class DMStore
{
    [JsonPropertyName("s")]
    public string? SessionToken { get; set; }

    [JsonPropertyName("g")]
    public string? NsaToken { get; set; }

    [JsonPropertyName("b")]
    public string? BulletToken { get; set; }


    [JsonPropertyName("bExp")]
    public long BulletTokenExpirationTimestamp { get; set; }

    [JsonPropertyName("bExp")]
    public string Country { get; set; } = "US";

    [JsonPropertyName("bExp")]
    public string Language { get; set; } = "en-US";


    [JsonIgnore]
    public ulong MessageId { get; set; }

    [JsonIgnore]
    public Memory<byte> AesKey { get; set; }
}
