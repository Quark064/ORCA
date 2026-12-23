using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.SideOrder;

public class SideOrderChip
{
    [JsonPropertyName("chipCategory")]
    public SideOrderChipCategory ChipCategory { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image? Image { get; set; }

    [JsonPropertyName("maxAccumulateCount")]
    public int? MaxAccumulateCount { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class SideOrderChipCategory
{
    [JsonPropertyName("categoryGroup")]
    public SideOrderChipCategoryGroup? CategoryGroup { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();
}

public class SideOrderChipCategoryGroup
{
    [JsonPropertyName("group")]
    public string Group { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image? Image { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("sideOrderChipCategoryGroupId")]
    public string? SideOrderChipCategoryGroupId { get; set; }
}

public class SideOrderChipRecord
{
    [JsonPropertyName("acquireCount")]
    public int AcquireCount { get; set; }

    [JsonPropertyName("chip")]
    public SideOrderChip Chip { get; set; } = new();

    [JsonPropertyName("currentAccumulateCount")]
    public int CurrentAccumulateCount { get; set; }

    [JsonPropertyName("highestAccumulateCount")]
    public int HighestAccumulateCount { get; set; }
}

public class SideOrderChipUsageRate
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("chipCategoryGroup")]
    public SideOrderChipCategoryGroup ChipCategoryGroup { get; set; } = new();

    [JsonPropertyName("usageRate")]
    public double UsageRate { get; set; }
}
