using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.GraphQL;

public class UserErrorCode
{
    [JsonPropertyName("code")]
    public int Code { get; set; }
}
