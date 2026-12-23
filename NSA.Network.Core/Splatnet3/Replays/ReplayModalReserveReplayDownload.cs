using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Replays;

public class ReplayModalReserveReplayDownload : GraphQuery<ReplayModalReserveReplayDownloadVariables>
{
    public override string RequestHash => "07e94ba8076b235d9b16c9e8d1714dfffbd4441c17225c36058b8a7ba44458b1";

    public required override ReplayModalReserveReplayDownloadVariables Variables { get; init; }
}

public class ReplayModalReserveReplayDownloadVariables
{
    [JsonPropertyName("input")]
    public required ReserveReplayInput Input { get; set; }
}

public class ReserveReplayInput
{
    [JsonPropertyName("id")]
    public required string Id { get; set; }
}

public class ReplayModalReserveReplayDownloadResponse : GraphQLResponse<ReplayModalReserveReplayDownloadData>
{
}

public class ReplayModalReserveReplayDownloadData
{
    [JsonPropertyName("reserveReplayDownload")]
    public ReserveReplayDownloadPayload ReserveReplayDownload { get; set; } = new();
}

public class ReplayReference
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class ReserveReplayDownloadPayload
{
    [JsonPropertyName("replay")]
    public ReplayReference Replay { get; set; } = new();

    [JsonPropertyName("userErrors")]
    public List<UserErrorCode>? UserErrors { get; set; }
}
