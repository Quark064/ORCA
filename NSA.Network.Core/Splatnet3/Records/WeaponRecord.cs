using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Records;

public class WeaponRecord : GraphQuery
{
    public override string RequestHash => "974fad8a1275b415c3386aa212b07eddc3f6582686e4fef286ec4043cdf17135";
}

public class WeaponRecordResponse : GraphQLResponse<WeaponRecordData>
{
}

public class WeaponRecordData
{
    [JsonPropertyName("weaponRecords")]
    public NodeList<RecordedWeapon> WeaponRecords { get; set; } = new();
}
