using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.GraphQL;

public class GraphQLError
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("locations")]
    public List<GraphQLErrorLocation>? Locations { get; set; }

    [JsonPropertyName("extensions")]
    public GraphQLErrorExtensions? Extensions { get; set; }

    [JsonPropertyName("path")]
    public List<string>? Path { get; set; }
}

public class GraphQLErrorLocation
{
    [JsonPropertyName("line")]
    public int Line { get; set; }

    [JsonPropertyName("column")]
    public int Column { get; set; }
}

public class GraphQLErrorExtensions
{
    [JsonPropertyName("problems")]
    public List<GraphQLErrorProblem>? Problems { get; set; }
}

public class GraphQLErrorProblem
{
    [JsonPropertyName("explanation")]
    public string Explanation { get; set; } = string.Empty;
}
