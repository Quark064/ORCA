using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.SideOrder;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderRecordEnemy : GraphQuery
{
    public override string RequestHash => "1eed33262150a80c5093892eec1ec098d41b9c67894a865da0fadaef6a2181f0";
}

public class SideOrderRecordEnemyResponse : GraphQLResponse<SideOrderRecordEnemyData>
{
}

public class SideOrderRecordEnemyData
{
    [JsonPropertyName("sideOrderRecord")]
    public SideOrderEnemyRecord? SideOrderRecord { get; set; }
}

public class SideOrderEnemyRecord : SideOrderRecordSummary
{
    [JsonPropertyName("defeatEnemyRecords")]
    public List<SideOrderDefeatEnemyRecord> DefeatEnemyRecords { get; set; } = [];
}

public class SideOrderDefeatEnemyRecord
{
    [JsonPropertyName("defeatCount")]
    public int DefeatCount { get; set; }

    [JsonPropertyName("enemy")]
    public SideOrderEnemy Enemy { get; set; } = new();
}
