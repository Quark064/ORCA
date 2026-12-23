using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class FestRecord : GraphQuery
{
    public override string RequestHash => "c8660a636e73dcbf55c12932bc301b1c9db2aa9a78939ff61bf77a0ea8ff0a88";
}

public class FestRecordResponse : GraphQLResponse<FestRecordData>
{
}

public class FestRecordData
{
    [JsonPropertyName("currentPlayer")]
    public FestCurrentPlayer CurrentPlayer { get; set; } = new();

    [JsonPropertyName("festRecords")]
    public NodeList<FestSummary> FestRecords { get; set; } = new();
}
