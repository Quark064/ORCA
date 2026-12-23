using NSA.Network.Core.Common.Interfaces;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Api;

public class GraphQuery : IRequestBase
{
    public required string RequestHash;
    public required string BulletToken;
    public required string Locale;

    public int Version = 1;

    public string URL => "https://api.lp1.av5ja.srv.nintendo.net/api/graphql";

    public virtual string BuildJsonBody() => SerializeRequest(new JsonObject());

    protected string SerializeRequest<TVariables>(TVariables variables)
    {
        var request = new GraphQueryRequest<TVariables>
        {
            Variables = variables,
            Extensions = new GraphQueryExtensions
            {
                PersistedQuery = new PersistedQuery
                {
                    Version = Version,
                    Sha256Hash = RequestHash
                }
            }
        };

        return JsonSerializer.Serialize(request, JsonSerializerOptions.Web);
    }
}

public class GraphQuery<TVariables> : GraphQuery where TVariables : class
{
    public TVariables? Variables;

    public override string BuildJsonBody() =>
        Variables is null ? base.BuildJsonBody() : SerializeRequest(Variables);
}

internal class GraphQueryRequest<TVariables>
{
    [JsonPropertyName("variables")]
    public required TVariables Variables { get; set; }

    [JsonPropertyName("extensions")]
    public required GraphQueryExtensions Extensions { get; set; }
}

internal class GraphQueryExtensions
{
    [JsonPropertyName("persistedQuery")]
    public required PersistedQuery PersistedQuery { get; set; }
}

internal class PersistedQuery
{
    [JsonPropertyName("version")]
    public required int Version { get; set; }

    [JsonPropertyName("sha256Hash")]
    public required string Sha256Hash { get; set; }
}
