using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Gesotown;

public class GesotownRefetch : GraphQuery
{
    public override string RequestHash => "681841689c2d0f8d3355b71918d6c9aedf68484dfcb06b144407df1c4873dea0";
}

public class GesotownRefetchResponse : GraphQLResponse<GesotownData>
{
}
