using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;

namespace NSA.Network.Core.Splatnet3.Catalog;

public class CatalogRefetch : GraphQuery
{
    public override string RequestHash => "c4f5474dfc5d7937618d8a38357ad1e78cc83d6019833b1b68d86a0ce8d4b9e5";
}

public class CatalogRefetchResponse : GraphQLResponse<CatalogData>
{
}
