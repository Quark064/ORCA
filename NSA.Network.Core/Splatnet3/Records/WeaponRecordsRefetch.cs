using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Records;

public class WeaponRecordsRefetch : GraphQuery
{
    public override string RequestHash => "2c759023cc7ea32b7ebddd6fd9b7995313cf08442b2f1f7285a766e75822b40a";
}

public class WeaponRecordsRefetchResponse : GraphQLResponse<WeaponRecordsRefetchData>
{
}

public class WeaponRecordsRefetchData
{
    [JsonPropertyName("weaponRecords")]
    public NodeList<RecordedWeapon> WeaponRecords { get; set; } = new();
}
