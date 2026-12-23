using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Events;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Events;

public class EventMatchRanking : GraphQuery
{
    public override string RequestHash => "875a827a6e460c3cd6b1921e6a0872d8b95a1fce6d52af79df67734c5cc8b527";
}

public class EventMatchRankingResponse : GraphQLResponse<EventMatchRankingData>
{
}

public class EventMatchRankingData
{
    [JsonPropertyName("leagueMatchRankingSeasons")]
    public EdgeList<LeagueMatchRankingSeason> LeagueMatchRankingSeasons { get; set; } = new();
}
