using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Festivals;

public class FestTeamSummary
{
    [JsonPropertyName("color")]
    public Color Color { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("teamName")]
    public string TeamName { get; set; } = string.Empty;
}

public class FestTeam : FestPlayerTeam
{
    [JsonPropertyName("myVoteState")]
    public FestVoteState? MyVoteState { get; set; }

    [JsonPropertyName("preVotes")]
    public ConnectionCount? PreVotes { get; set; }

    [JsonPropertyName("result")]
    public FestTeamResult? Result { get; set; }

    [JsonPropertyName("role")]
    public FestTeamRole? Role { get; set; }

    [JsonPropertyName("votes")]
    public ConnectionCount? Votes { get; set; }
}

public class FestVotingTeam : FestPlayerTeam
{
    [JsonPropertyName("preVotes")]
    public NodeList<FestVote>? PreVotes { get; set; }

    [JsonPropertyName("votes")]
    public NodeList<FestVote>? Votes { get; set; }
}

public class FestPlayerTeam
{
    [JsonPropertyName("color")]
    public Color Color { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("teamName")]
    public string TeamName { get; set; } = string.Empty;
}

public class FestTeamStanding
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("result")]
    public FestTeamOutcome? Result { get; set; }

    [JsonPropertyName("teamName")]
    public string TeamName { get; set; } = string.Empty;
}

public class ActiveFestTeam
{
    [JsonPropertyName("color")]
    public Color Color { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class FestTeamResult
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("challengeContributionRatio")]
    public double ChallengeContributionRatio { get; set; }

    [JsonPropertyName("horagaiRatio")]
    public double HoragaiRatio { get; set; }

    [JsonPropertyName("isChallengeContributionRatioTop")]
    public bool IsChallengeContributionRatioTop { get; set; }

    [JsonPropertyName("isHoragaiRatioTop")]
    public bool IsHoragaiRatioTop { get; set; }

    [JsonPropertyName("isRegularContributionRatioTop")]
    public bool IsRegularContributionRatioTop { get; set; }

    [JsonPropertyName("isTricolorContributionRatioTop")]
    public bool? IsTricolorContributionRatioTop { get; set; }

    [JsonPropertyName("isVoteRatioTop")]
    public bool IsVoteRatioTop { get; set; }

    [JsonPropertyName("isWinner")]
    public bool IsWinner { get; set; }

    [JsonPropertyName("regularContributionRatio")]
    public double RegularContributionRatio { get; set; }

    [JsonPropertyName("tricolorContributionRatio")]
    public double? TricolorContributionRatio { get; set; }

    [JsonPropertyName("voteRatio")]
    public double VoteRatio { get; set; }
}

public class FestTeamRankings
{
    [JsonPropertyName("rankingHolders")]
    public Connection<FestRankingHolder> RankingHolders { get; set; } = new();
}

public class FestTeamOutcome
{
    [JsonPropertyName("isWinner")]
    public bool IsWinner { get; set; }
}

public class FestVote
{
    [JsonPropertyName("playerName")]
    public string PlayerName { get; set; } = string.Empty;

    [JsonPropertyName("userIcon")]
    public Image UserIcon { get; set; } = new();
}
