using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.GraphQL;

public class NodeList<T>
{
    [JsonPropertyName("nodes")]
    public List<T> Nodes { get; set; } = [];
}

public class CountedNodeList<T> : NodeList<T>
{
    [JsonPropertyName("totalCount")]
    public int TotalCount { get; set; }
}

public class ConnectionCount
{
    [JsonPropertyName("totalCount")]
    public int TotalCount { get; set; }
}

public class Edge<T> where T : class, new()
{
    [JsonPropertyName("node")]
    public T Node { get; set; } = new();
}

public class CursorEdge<T> : Edge<T> where T : class, new()
{
    [JsonPropertyName("cursor")]
    public string Cursor { get; set; } = string.Empty;
}

public class EdgeList<T> where T : class, new()
{
    [JsonPropertyName("edges")]
    public List<Edge<T>> Edges { get; set; } = [];
}

public class Connection<T> where T : class, new()
{
    [JsonPropertyName("edges")]
    public List<CursorEdge<T>> Edges { get; set; } = [];

    [JsonPropertyName("pageInfo")]
    public PageInfo PageInfo { get; set; } = new();
}

public class CursorPaginationVariables
{
    [JsonPropertyName("cursor")]
    public string? Cursor { get; set; }

    [JsonPropertyName("first")]
    public int First { get; set; } = 10;
}

public class PageInfo
{
    [JsonPropertyName("endCursor")]
    public string? EndCursor { get; set; }

    [JsonPropertyName("hasNextPage")]
    public bool HasNextPage { get; set; }
}
