using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Records;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Records;

public class WeaponHistoryPagination : GraphQuery<CursorPaginationVariables>
{
    public override string RequestHash => "aca45d943fb673c910073249a252c29794356f3fec5657abc6d83006e647b00f";

    public required override CursorPaginationVariables Variables { get; init; }
}

public class WeaponHistoryPaginationResponse : GraphQLResponse<WeaponHistoryPaginationData>
{
}

public class WeaponHistoryPaginationData
{
    [JsonPropertyName("playHistory")]
    public WeaponHistoryPage PlayHistory { get; set; } = new();
}

public class WeaponHistoryPage
{
    [JsonPropertyName("weaponHistories")]
    public Connection<WeaponHistory> WeaponHistories { get; set; } = new();
}
