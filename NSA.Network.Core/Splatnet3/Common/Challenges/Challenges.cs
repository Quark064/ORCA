using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Challenges;

public class ChallengeHome : ChallengeInfo
{
    [JsonPropertyName("challengeJourneys")]
    public NodeList<ChallengeJourneySummary> ChallengeJourneys { get; set; } = new();
}

public class ChallengeInfo : ChallengeProgress
{
    [JsonPropertyName("state")]
    public ChallengeState State { get; set; }
}

public class ChallengeProgress
{
    [JsonPropertyName("currentPaintPoint")]
    public int CurrentPaintPoint { get; set; }
}

public class ChallengeJourneySummary
{
    [JsonPropertyName("challengeCount")]
    public int ChallengeCount { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("state")]
    public ChallengeState State { get; set; }

    [JsonPropertyName("subName")]
    public string SubName { get; set; } = string.Empty;

    [JsonPropertyName("supportedCount")]
    public int SupportedCount { get; set; }
}

public class JourneyChallenges
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("challenges")]
    public List<ChallengeDetails> Challenges { get; set; } = [];

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("subName")]
    public string SubName { get; set; } = string.Empty;
}

public class ChallengeJourney
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("challenges")]
    public List<ChallengeSummary> Challenges { get; set; } = [];

    [JsonPropertyName("desc")]
    public string Desc { get; set; } = string.Empty;

    [JsonPropertyName("gratitude")]
    public string? Gratitude { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("reward")]
    public GearReward Reward { get; set; } = new();

    [JsonPropertyName("state")]
    public ChallengeState State { get; set; }

    [JsonPropertyName("subName")]
    public string SubName { get; set; } = string.Empty;
}

public class ChallengeDetails : ChallengeSummary
{
    [JsonPropertyName("desc")]
    public string Desc { get; set; } = string.Empty;

    [JsonPropertyName("reward")]
    public ChallengeReward? Reward { get; set; }
}

public class ChallengeSummary
{
    [JsonPropertyName("challengeNumber")]
    public int ChallengeNumber { get; set; }

    [JsonPropertyName("goalPoint")]
    public int GoalPoint { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("isSupported")]
    public bool IsSupported { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class ChallengeReward
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("byname")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Byname { get; set; }

    [JsonPropertyName("downloadIcons")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<DownloadIcon>? DownloadIcons { get; set; }

    [JsonPropertyName("downloadImages")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<DownloadImage>? DownloadImages { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public RewardImage? Image { get; set; }

    [JsonPropertyName("name")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Name { get; set; }

    [JsonPropertyName("sampleImage")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Image? SampleImage { get; set; }
}

public class DownloadIcon
{
    [JsonPropertyName("bgColor")]
    public string BgColor { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}
