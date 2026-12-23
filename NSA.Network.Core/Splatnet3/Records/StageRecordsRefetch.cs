using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Records;

public class StageRecordsRefetch : GraphQuery
{
    public override string RequestHash => "25dbf592793a590b6f8cfb0a62823aa02429b406a590333627d8ea703b190dfd";
}

public class StageRecordsRefetchResponse : GraphQLResponse<StageRecordData>
{
}
