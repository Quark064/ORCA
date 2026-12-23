using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.SideOrder;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderRecordChallenge : GraphQuery
{
    public override string RequestHash => "ce1ed302f8cc7c050751fa73ac2a8ae96d4795b1e8a25d27b9cea574983e837b";
}

public class SideOrderRecordChallengeResponse : GraphQLResponse<SideOrderRecordChallengeData>
{
}

public class SideOrderRecordChallengeData
{
    [JsonPropertyName("sideOrderRecord")]
    public SideOrderChallengeRecord? SideOrderRecord { get; set; }
}

public class SideOrderChallengeRecord
{
    [JsonPropertyName("chipUsageRates")]
    public List<SideOrderChipUsageRate> ChipUsageRates { get; set; } = [];

    [JsonPropertyName("highestScoreTryResult")]
    public SideOrderTryResult? HighestScoreTryResult { get; set; }

    [JsonPropertyName("tryResults")]
    public NodeList<SideOrderTryResult> TryResults { get; set; } = new();
}
