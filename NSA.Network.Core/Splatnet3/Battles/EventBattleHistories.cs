using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class EventBattleHistories : GraphQuery
{
    public override string RequestHash => "e47f9aac5599f75c842335ef0ab8f4c640e8bf2afe588a3b1d4b480ee79198ac";
}

public class EventBattleHistoriesResponse : GraphQLResponse<EventBattleHistoriesData>
{
}

public class EventBattleHistoriesData
{
    [JsonPropertyName("eventBattleHistories")]
    public EventBattleHistory EventBattleHistories { get; set; } = new();
}
