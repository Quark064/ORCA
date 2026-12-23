using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Records;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Records;

public class XMatchHistoryPagination : GraphQuery<CursorPaginationVariables>
{
    public override string RequestHash => "769f4a15251afa5066f7d6e0fa7ed892b682aec707c789a00391442a8224f089";

    public required override CursorPaginationVariables Variables { get; init; }
}

public class XMatchHistoryPaginationResponse : GraphQLResponse<XMatchHistoryPaginationData>
{
}

public class XMatchHistoryPaginationData
{
    [JsonPropertyName("playHistory")]
    public SeasonHistoryPage PlayHistory { get; set; } = new();
}

public class SeasonHistoryPage
{
    [JsonPropertyName("seasonHistories")]
    public Connection<SeasonHistory> SeasonHistories { get; set; } = new();
}
