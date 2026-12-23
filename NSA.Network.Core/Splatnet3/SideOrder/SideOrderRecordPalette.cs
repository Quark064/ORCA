using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.SideOrder;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.SideOrder;

public class SideOrderRecordPalette : GraphQuery
{
    public override string RequestHash => "3464ece725b5f1620721d3a8415a21eeecaef71ed1a9a521199177e8f88b9984";
}

public class SideOrderRecordPaletteResponse : GraphQLResponse<SideOrderRecordPaletteData>
{
}

public class SideOrderRecordPaletteData
{
    [JsonPropertyName("sideOrderRecord")]
    public SideOrderPaletteCollection? SideOrderRecord { get; set; }
}

public class SideOrderPaletteCollection
{
    [JsonPropertyName("palettes")]
    public List<SideOrderPaletteRecord> Palettes { get; set; } = [];

    [JsonPropertyName("reward")]
    public SideOrderWallpaperReward? Reward { get; set; }
}
