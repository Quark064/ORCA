using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Records;

public class HeroHistoryRefetch : GraphQuery
{
    public override string RequestHash => "c6cb0b7cfd8721e90e3a85d3340d190c7f9c759b6b5e627900f5456fec61f6ff";
}

public class HeroHistoryRefetchResponse : GraphQLResponse<HeroHistoryData>
{
}
