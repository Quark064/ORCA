using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class FestRecord : GraphQuery
{
    public override string RequestHash => "2e2faf16315ace9e4bc83cf11d5a2598292d36c9192a7ab1bf758d2f8fee2870";
}

public class FestRecordResponse : GraphQLResponse<FestRecordData>
{
}

public class FestRecordData
{
    [JsonPropertyName("currentPlayer")]
    public FestCurrentPlayer CurrentPlayer { get; set; } = new();

    [JsonPropertyName("festRecords")]
    public Connection<FestSummary> FestRecords { get; set; } = new();
}
