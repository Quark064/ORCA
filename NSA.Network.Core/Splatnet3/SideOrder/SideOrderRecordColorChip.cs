using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.SideOrder;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderRecordColorChip : GraphQuery
{
    public override string RequestHash => "4da51aad1d800c62b3b637b4aee16285734db5a081b0287ee6347bea611697b6";
}

public class SideOrderRecordColorChipResponse : GraphQLResponse<SideOrderRecordColorChipData>
{
}

public class SideOrderRecordColorChipData
{
    [JsonPropertyName("sideOrderRecord")]
    public SideOrderColorChipRecord? SideOrderRecord { get; set; }
}

public class SideOrderColorChipRecord
{
    [JsonPropertyName("droneColorChips")]
    public NodeList<SideOrderChipRecord> DroneColorChips { get; set; } = new();

    [JsonPropertyName("luckyColorChips")]
    public NodeList<SideOrderChipRecord> LuckyColorChips { get; set; } = new();

    [JsonPropertyName("moveColorChips")]
    public NodeList<SideOrderChipRecord> MoveColorChips { get; set; } = new();

    [JsonPropertyName("powerColorChips")]
    public NodeList<SideOrderChipRecord> PowerColorChips { get; set; } = new();

    [JsonPropertyName("rangeColorChips")]
    public NodeList<SideOrderChipRecord> RangeColorChips { get; set; } = new();

    [JsonPropertyName("supportColorChips")]
    public NodeList<SideOrderChipRecord> SupportColorChips { get; set; } = new();
}
