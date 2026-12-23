using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class CurrentFest : GraphQuery
{
    public override string RequestHash => "980af9d079ce2a6fa63893d2cd1917b70a229a222b24bbf8201f48d814ff48f0";
}

public class CurrentFestResponse : GraphQLResponse<CurrentFestData>
{
}

public class CurrentFestData
{
    [JsonPropertyName("currentFest")]
    public ActiveFest? CurrentFest { get; set; }
}
