using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Records;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Records;

public class HeroHistory : GraphQuery
{
    public override string RequestHash => "71019ce4389463d9e2a71632e111eb453ca528f4f794aefd861dff23d9c18147";
}

public class HeroHistoryResponse : GraphQLResponse<HeroHistoryData>
{
}

public class HeroHistoryData
{
    [JsonPropertyName("heroRecord")]
    public HeroRecord HeroRecord { get; set; } = new();
}
