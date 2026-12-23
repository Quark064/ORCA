using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class DefeatEnemyRecordRefetch : GraphQuery
{
    public override string RequestHash => "f79466b7aaf0a4a94332791074e3eba9e0b4941d8ca3098ca22ef851b260dc2c";
}

public class DefeatEnemyRecordRefetchResponse : GraphQLResponse<DefeatEnemyRecordRefetchData>
{
}

public class DefeatEnemyRecordRefetchData
{
    [JsonPropertyName("coopRecord")]
    public CoopDefeatRecords CoopRecord { get; set; } = new();
}

public class CoopDefeatRecords
{
    [JsonPropertyName("defeatBossRecords")]
    public List<CoopDefeatEnemyRecord> DefeatBossRecords { get; set; } = [];

    [JsonPropertyName("defeatEnemyRecords")]
    public List<CoopDefeatEnemyRecord> DefeatEnemyRecords { get; set; } = [];
}
