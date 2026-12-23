using NSA.Network.Core.Common.Interfaces;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Accounts.Connect.v1;

public class ApiSessionToken : IRequestBase
{
    public required string SessionTokenCode;
    public required string SessionTokenCodeVerifier;

    public string ClientId = "71b963c1b7b6d119";

    public string URL => "https://accounts.nintendo.com/connect/1.0.0/api/session_token";

    public IReadOnlyDictionary<string, string> BuildFormFields()
    {
        return new Dictionary<string, string>
        {
            { "client_id", ClientId },
            { "session_token_code", SessionTokenCode },
            { "session_token_code_verifier", SessionTokenCodeVerifier }
        };
    }
}

public class ApiSessionTokenResponse
{
    [JsonPropertyName("session_token")]
    public string? SessionToken {  get; set; }

    [JsonPropertyName("code")]
    public string? Code {  get; set; }
}
