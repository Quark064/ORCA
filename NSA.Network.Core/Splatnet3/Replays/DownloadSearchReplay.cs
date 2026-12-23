using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Replays;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Replays;

public class DownloadSearchReplay : GraphQuery<DownloadSearchReplayVariables>
{
    public override string RequestHash => "2805ee5182dd44c5114a1e6cfa57b2bcbbe9173c7e52069cc85a518de49c2191";

    public required override DownloadSearchReplayVariables Variables { get; init; }
}

public class DownloadSearchReplayVariables
{
    [JsonPropertyName("code")]
    public required string Code { get; set; }
}

public class DownloadSearchReplayResponse : GraphQLResponse<DownloadSearchReplayData>
{
}

public class DownloadSearchReplayData
{
    [JsonPropertyName("replay")]
    public ReplayDetails? Replay { get; set; }
}
