using NSA.Network.Core.Common.Interfaces;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Accounts.Connect.v1;

public class ApiToken : IRequestBase
{
    public required string SessionToken;

    public string URL => "https://accounts.nintendo.com/connect/1.0.0/api/token";

    public string BuildJsonBody()
    {
        var request = new ApiTokenRequest
        {
            ClientId = "71b963c1b7b6d119",
            SessionToken = SessionToken,
            GrantType = "urn:ietf:params:oauth:grant-type:jwt-bearer-session-token"
        };

        return JsonSerializer.Serialize(request, JsonSerializerOptions.Web);
    }
}

internal class ApiTokenRequest
{
    [JsonPropertyName("client_id")]
    public required string ClientId { get; set; }

    [JsonPropertyName("session_token")]
    public required string SessionToken { get; set; }

    [JsonPropertyName("grant_type")]
    public required string GrantType { get; set; }
}

public class ApiTokenResponse
{
    [JsonPropertyName("access_token")]
    public required string AccessToken { get; set; }

    [JsonPropertyName("id_token")]
    public required string IdToken { get; set; }
}