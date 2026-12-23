using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Events;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Events;

public class EventMatchRanking : GraphQuery
{
    public override string RequestHash => "bf5cefda9fb6a7511fe4620a0be0c7492ca56ae10f41790cf490bbe8904fefea";
}

public class EventMatchRankingResponse : GraphQLResponse<EventMatchRankingData>
{
}

public class EventMatchRankingData
{
    [JsonPropertyName("leagueMatchRankingSeasons")]
    public Connection<LeagueMatchRankingSeason> LeagueMatchRankingSeasons { get; set; } = new();
}
