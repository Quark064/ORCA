using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Records;

public class WeaponRecordsRefetch : GraphQuery
{
    public override string RequestHash => "7d7194a98cb7b0b235f15f98a622fab4945992fd268101e24443db82569dd25d";
}

public class WeaponRecordsRefetchResponse : GraphQLResponse<WeaponRecordData>
{
}
