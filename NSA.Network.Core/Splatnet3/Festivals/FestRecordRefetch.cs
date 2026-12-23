using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Festivals;

// SplatNet 3 no longer publishes a separate refetch query for the initial page.
public class FestRecordRefetch : FestRecord
{
}

public class FestRecordRefetchResponse : GraphQLResponse<FestRecordData>
{
}
