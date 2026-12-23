using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class ChallengeRefetch : GraphQuery
{
    public override string RequestHash => "636c7f8180469847bbfe005afb589ee041bc8ca653c2a26d07987e582179fcad";
}

public class ChallengeRefetchResponse : GraphQLResponse<ChallengeData>
{
}
