using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopHistory : GraphQuery
{
    public override string RequestHash => "e11a8cf2c3de7348495dea5cdcaa25e0c153541c4ed63f044b6c174bc5b703df";
}

public class CoopHistoryResponse : GraphQLResponse<CoopHistoryData>
{
}

public class CoopHistoryData
{
    [JsonPropertyName("coopResult")]
    public CoopResult CoopResult { get; set; } = new();
}
