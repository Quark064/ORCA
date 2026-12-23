using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Challenges;

public class ChallengeRefetch : GraphQuery
{
    public override string RequestHash => "818b2bc11b278fad6dc16cf84a2030b70a506e8bc6e20f490c07d7934337a5cd";
}

public class ChallengeRefetchResponse : GraphQLResponse<ChallengeData>
{
}
