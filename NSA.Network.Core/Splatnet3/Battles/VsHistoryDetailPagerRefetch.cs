using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class VsHistoryDetailPagerRefetch : GraphQuery<VsHistoryDetailPagerRefetchVariables>
{
    public override string RequestHash => "973ca7012d8e94da97506cd39dfbb2a45eaae6e382607b650533d4f5077d840d";

    public required override VsHistoryDetailPagerRefetchVariables Variables { get; init; }
}

public class VsHistoryDetailPagerRefetchVariables
{
    [JsonPropertyName("vsResultId")]
    public required string VsResultId { get; set; }
}

public class VsHistoryDetailPagerRefetchResponse : GraphQLResponse<VsHistoryDetailPagerRefetchData>
{
}

public class VsHistoryDetailPagerRefetchData
{
    [JsonPropertyName("vsHistoryDetail")]
    public BattlePager? VsHistoryDetail { get; set; }
}
