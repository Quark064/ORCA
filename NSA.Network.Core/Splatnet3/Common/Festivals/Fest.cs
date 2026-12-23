using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Festivals;

public class FestDetails
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("isVotable")]
    public bool IsVotable { get; set; }

    [JsonPropertyName("lang")]
    public string Lang { get; set; } = string.Empty;

    [JsonPropertyName("myTeam")]
    public FestTeamSummary? MyTeam { get; set; }

    [JsonPropertyName("playerResult")]
    public FestPlayerResult? PlayerResult { get; set; }

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;

    [JsonPropertyName("state")]
    public FestState State { get; set; }

    [JsonPropertyName("teams")]
    public List<FestTeam> Teams { get; set; } = [];

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("undecidedVotes")]
    public ConnectionCount? UndecidedVotes { get; set; }
}

public class FestVotingStatus
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("lang")]
    public string Lang { get; set; } = string.Empty;

    [JsonPropertyName("teams")]
    public List<FestVotingTeam> Teams { get; set; } = [];

    [JsonPropertyName("undecidedVotes")]
    public NodeList<FestVote>? UndecidedVotes { get; set; }
}

public class FestSummary
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("endTime")]
    public string EndTime { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("lang")]
    public string Lang { get; set; } = string.Empty;

    [JsonPropertyName("myTeam")]
    public FestPlayerTeam? MyTeam { get; set; }

    [JsonPropertyName("playerResult")]
    public FestPlayerGrade? PlayerResult { get; set; }

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;

    [JsonPropertyName("state")]
    public FestState State { get; set; }

    [JsonPropertyName("teams")]
    public List<FestTeamStanding> Teams { get; set; } = [];

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
}

public class ActiveFest
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("state")]
    public FestState State { get; set; }

    [JsonPropertyName("teams")]
    public List<ActiveFestTeam> Teams { get; set; } = [];
}

public class FestPlayerResult
{
    [JsonPropertyName("challengeContributionAverage")]
    public double? ChallengeContributionAverage { get; set; }

    [JsonPropertyName("challengeContributionTotal")]
    public double? ChallengeContributionTotal { get; set; }

    [JsonPropertyName("grade")]
    public string Grade { get; set; } = string.Empty;

    [JsonPropertyName("horagai")]
    public int Horagai { get; set; }

    [JsonPropertyName("maxFestPower")]
    public double? MaxFestPower { get; set; }

    [JsonPropertyName("regularContributionAverage")]
    public double RegularContributionAverage { get; set; }

    [JsonPropertyName("regularContributionTotal")]
    public double RegularContributionTotal { get; set; }

    [JsonPropertyName("tricolorContributionAverage")]
    public double? TricolorContributionAverage { get; set; }

    [JsonPropertyName("tricolorContributionEnabled")]
    public bool TricolorContributionEnabled { get; set; }

    [JsonPropertyName("tricolorContributionTotal")]
    public double? TricolorContributionTotal { get; set; }
}

public class FestPlayerGrade
{
    [JsonPropertyName("grade")]
    public string Grade { get; set; } = string.Empty;
}
