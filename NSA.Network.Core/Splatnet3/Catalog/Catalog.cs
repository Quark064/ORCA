using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Catalog;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Catalog;

public class Catalog : GraphQuery
{
    public override string RequestHash => "40b62e4734f22a6009f1951fc1d03366b14a70833cb96a9a46c0e9b7043c67ef";
}

public class CatalogResponse : GraphQLResponse<CatalogData>
{
}

public class CatalogData
{
    [JsonPropertyName("catalog")]
    public CatalogDetails Catalog { get; set; } = new();
}
