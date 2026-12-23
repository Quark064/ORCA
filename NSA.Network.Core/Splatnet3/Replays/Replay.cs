using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Replays;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Replays;

public class Replay : GraphQuery
{
    public override string RequestHash => "3af48164d1176e8a88fb5321f5fb2daf9dde00b314170f1848a30e1825fc828e";
}

public class ReplayResponse : GraphQLResponse<ReplayData>
{
}

public class ReplayData
{
    [JsonPropertyName("currentFest")]
    public ActiveFest? CurrentFest { get; set; }

    [JsonPropertyName("replays")]
    public NodeList<ReplayDetails> Replays { get; set; } = new();
}
