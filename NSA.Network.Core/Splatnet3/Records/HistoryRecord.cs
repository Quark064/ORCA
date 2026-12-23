using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using NSA.Network.Core.Splatnet3.Common.Records;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Records;

public class HistoryRecord : GraphQuery
{
    public override string RequestHash => "a654ecc80161a7ca5c38761c1d9e502d405eae764e2d343618b9c74b1dc0a80f";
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
