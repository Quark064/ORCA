using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Records;

public class StageRecord : GraphQuery
{
    public override string RequestHash => "c8b31c491355b4d889306a22bd9003ac68f8ce31b2d5345017cdd30a2c8056f3";
}

public class StageRecordResponse : GraphQLResponse<StageRecordData>
{
}

public class StageRecordData
{
    [JsonPropertyName("stageRecords")]
    public NodeList<RecordedStage> StageRecords { get; set; } = new();
}
