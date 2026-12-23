using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Outfits;

public class ShareMyOutfit : GraphQuery<ShareMyOutfitVariables>
{
    public override string RequestHash => "5502b09121f5e18bec8fefbe80cce21e1641624b579c57c1992b30dcff612b44";

    public required override ShareMyOutfitVariables Variables { get; init; }
}

public class ShareMyOutfitVariables
{
    [JsonPropertyName("myOutfitIndex")]
    public required int MyOutfitIndex { get; set; }

    [JsonPropertyName("timezoneOffset")]
    public int TimezoneOffset { get; set; }
}

public class ShareMyOutfitResponse : GraphQLResponse<ShareMyOutfitData>
{
}

public class ShareMyOutfitData
{
    [JsonPropertyName("myOutfitShare")]
    public MyOutfitShare MyOutfitShare { get; set; } = new();
}

public class MyOutfitShare
{
    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();
}
