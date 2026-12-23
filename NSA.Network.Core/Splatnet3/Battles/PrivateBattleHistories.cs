using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class PrivateBattleHistories : GraphQuery
{
    public override string RequestHash => "fef94f39b9eeac6b2fac4de43bc0442c16a9f2df95f4d367dd8a79d7c5ed5ce7";
}

public class PrivateBattleHistoriesResponse : GraphQLResponse<PrivateBattleHistoriesData>
{
}

public class PrivateBattleHistoriesData
{
    [JsonPropertyName("privateBattleHistories")]
    public PrivateBattleHistory PrivateBattleHistories { get; set; } = new();
}
