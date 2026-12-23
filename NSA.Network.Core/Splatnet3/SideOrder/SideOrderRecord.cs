using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderRecord : GraphQuery
{
    public override string RequestHash => "d5938657c26ef9a328aacc3ced0e88658c4262bb671346c68aa79822effbf4ed";
}

public class SideOrderRecordResponse : GraphQLResponse<SideOrderRecordData>
{
}

public class SideOrderRecordData
{
    [JsonPropertyName("sideOrderRecord")]
    public SideOrderRecordSummary? SideOrderRecord { get; set; }
}

public class SideOrderRecordSummary
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;
}
