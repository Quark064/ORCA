using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderRecordChallengeRefetch : GraphQuery
{
    public override string RequestHash => "0e6745b2fd923261f0f3dd51eb180a80a03d256ffcac2a60d17ad87b84fc3be7";
}

public class SideOrderRecordChallengeRefetchResponse : GraphQLResponse<SideOrderRecordChallengeData>
{
}
