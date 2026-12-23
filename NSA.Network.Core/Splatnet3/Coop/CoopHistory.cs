using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopHistory : GraphQuery
{
    public override string RequestHash => "0f8c33970a425683bb1bdecca50a0ca4fb3c3641c0b2a1237aedfde9c0cb2b8f";
}

public class CoopHistoryResponse : GraphQLResponse<CoopHistoryData>
{
}

public class CoopHistoryData
{
    [JsonPropertyName("coopResult")]
    public CoopResult CoopResult { get; set; } = new();
}
