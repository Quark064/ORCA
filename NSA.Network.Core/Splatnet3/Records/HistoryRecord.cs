using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using NSA.Network.Core.Splatnet3.Common.Records;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Records;

public class HistoryRecord : GraphQuery
{
    public override string RequestHash => "0a62c0152f27c4218cf6c87523377521c2cff76a4ef0373f2da3300079bf0388";
}

public class HistoryRecordResponse : GraphQLResponse<HistoryRecordData>
{
}

public class HistoryRecordData
{
    [JsonPropertyName("currentPlayer")]
    public PlayerProfile CurrentPlayer { get; set; } = new();

    [JsonPropertyName("playHistory")]
    public PlayHistory PlayHistory { get; set; } = new();
}
