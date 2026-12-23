using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.GraphQL;

public class GraphQLResponse<TData> where TData : class
{
    [JsonPropertyName("data")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TData? Data { get; set; }

    [JsonPropertyName("errors")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<GraphQLError>? Errors { get; set; }
}
