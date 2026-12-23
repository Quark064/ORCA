using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Festivals;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Festivals;

public class VotesUpdateFestVote : GraphQuery<VotesUpdateFestVoteVariables>
{
    public override string RequestHash => "b0830a3c3c9d8aa6ed83e200aed6b008f992acdba4550ab4399417c1f765e7e3";

    public required override VotesUpdateFestVoteVariables Variables { get; init; }
}

public class VotesUpdateFestVoteVariables
{
    [JsonPropertyName("teamId")]
    public required string TeamId { get; set; }
}

public class VotesUpdateFestVoteResponse : GraphQLResponse<VotesUpdateFestVoteData>
{
}

public class VotesUpdateFestVoteData
{
    [JsonPropertyName("updateFestVote")]
    public UpdateFestVotePayload UpdateFestVote { get; set; } = new();
}

public class UpdatedFest
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("isVotable")]
    public bool IsVotable { get; set; }

    [JsonPropertyName("teams")]
    public List<UpdatedFestTeam> Teams { get; set; } = [];

    [JsonPropertyName("undecidedVotes")]
    public CountedNodeList<FestVote>? UndecidedVotes { get; set; }
}

public class UpdatedFestTeam : FestPlayerTeam
{
    [JsonPropertyName("myVoteState")]
    public FestVoteState? MyVoteState { get; set; }

    [JsonPropertyName("preVotes")]
    public CountedNodeList<FestVote>? PreVotes { get; set; }

    [JsonPropertyName("votes")]
    public CountedNodeList<FestVote>? Votes { get; set; }
}

public class UpdateFestVotePayload
{
    [JsonPropertyName("fest")]
    public UpdatedFest? Fest { get; set; }

    [JsonPropertyName("userErrors")]
    public List<UserErrorCode>? UserErrors { get; set; }
}
