using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.SideOrder;

public class SideOrderTryDetail : SideOrderTryResult
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("availableChipSlotCount")]
    public int AvailableChipSlotCount { get; set; }

    [JsonPropertyName("bossHackLevel")]
    public int BossHackLevel { get; set; }

    [JsonPropertyName("bossHackSettings")]
    public NodeList<SideOrderHackSetting> BossHackSettings { get; set; } = new();

    [JsonPropertyName("chips")]
    public NodeList<SideOrderChip> Chips { get; set; } = new();

    [JsonPropertyName("coin")]
    public int Coin { get; set; }

    [JsonPropertyName("droneColorChips")]
    public CountedNodeList<SideOrderChipRecord> DroneColorChips { get; set; } = new();

    [JsonPropertyName("droneHackLevel")]
    public int DroneHackLevel { get; set; }

    [JsonPropertyName("droneHackSettings")]
    public NodeList<SideOrderHackSetting> DroneHackSettings { get; set; } = new();

    [JsonPropertyName("firstBoss")]
    public SideOrderEnemy? FirstBoss { get; set; }

    [JsonPropertyName("gemHackLevel")]
    public int GemHackLevel { get; set; }

    [JsonPropertyName("gemHackSettings")]
    public NodeList<SideOrderHackSetting> GemHackSettings { get; set; } = new();

    [JsonPropertyName("hackTotalLevel")]
    public int HackTotalLevel { get; set; }

    [JsonPropertyName("ikuraHackLevel")]
    public int IkuraHackLevel { get; set; }

    [JsonPropertyName("ikuraHackSettings")]
    public NodeList<SideOrderHackSetting> IkuraHackSettings { get; set; } = new();

    [JsonPropertyName("lastStage")]
    public SideOrderLastStage? LastStage { get; set; }

    [JsonPropertyName("luckyColorChips")]
    public CountedNodeList<SideOrderChipRecord> LuckyColorChips { get; set; } = new();

    [JsonPropertyName("moveColorChips")]
    public CountedNodeList<SideOrderChipRecord> MoveColorChips { get; set; } = new();

    [JsonPropertyName("paidCoin")]
    public int PaidCoin { get; set; }

    [JsonPropertyName("paletteKeyStatus")]
    public List<int> PaletteKeyStatus { get; set; } = [];

    [JsonPropertyName("pearl")]
    public int Pearl { get; set; }

    [JsonPropertyName("pearlRate")]
    public double? PearlRate { get; set; }

    [JsonPropertyName("playerHackLevel")]
    public int PlayerHackLevel { get; set; }

    [JsonPropertyName("playerHackSettings")]
    public NodeList<SideOrderHackSetting> PlayerHackSettings { get; set; } = new();

    [JsonPropertyName("points")]
    public Connection<SideOrderTryPoint> Points { get; set; } = new();

    [JsonPropertyName("powerColorChips")]
    public CountedNodeList<SideOrderChipRecord> PowerColorChips { get; set; } = new();

    [JsonPropertyName("randomHackLevel")]
    public int RandomHackLevel { get; set; }

    [JsonPropertyName("randomHackSettings")]
    public NodeList<SideOrderHackSetting> RandomHackSettings { get; set; } = new();

    [JsonPropertyName("rangeColorChips")]
    public CountedNodeList<SideOrderChipRecord> RangeColorChips { get; set; } = new();

    [JsonPropertyName("retry")]
    public int Retry { get; set; }

    [JsonPropertyName("secondBoss")]
    public SideOrderEnemy? SecondBoss { get; set; }

    [JsonPropertyName("shopHackLevel")]
    public int ShopHackLevel { get; set; }

    [JsonPropertyName("shopHackSettings")]
    public NodeList<SideOrderHackSetting> ShopHackSettings { get; set; } = new();

    [JsonPropertyName("supportColorChips")]
    public CountedNodeList<SideOrderChipRecord> SupportColorChips { get; set; } = new();
}

public class SideOrderTryPoint
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("chip")]
    public SideOrderChip? Chip { get; set; }

    [JsonPropertyName("chipIndex")]
    public int? ChipIndex { get; set; }

    [JsonPropertyName("kind")]
    public int Kind { get; set; }

    [JsonPropertyName("point")]
    public int Point { get; set; }
}

public class SideOrderLastStage
{
    [JsonPropertyName("boss")]
    public SideOrderNamedItem? Boss { get; set; }

    [JsonPropertyName("difficulty")]
    public int Difficulty { get; set; }

    [JsonPropertyName("feverChipCategoryGroup")]
    public SideOrderNamedItem? FeverChipCategoryGroup { get; set; }

    [JsonPropertyName("rule")]
    public SideOrderNamedItem? Rule { get; set; }

    [JsonPropertyName("stage")]
    public SideOrderNamedItem Stage { get; set; } = new();

    [JsonPropertyName("subGoal")]
    public SideOrderNamedItem? SubGoal { get; set; }

    [JsonPropertyName("troubleEvent")]
    public SideOrderNamedItem? TroubleEvent { get; set; }
}

public class SideOrderNamedItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image? Image { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class SideOrderHackSetting
{
    [JsonPropertyName("currentLevel")]
    public int CurrentLevel { get; set; }

    [JsonPropertyName("hack")]
    public SideOrderHack Hack { get; set; } = new();
}

public class SideOrderHack : SideOrderNamedItem
{
    [JsonPropertyName("hackCategory")]
    public SideOrderNamedItem HackCategory { get; set; } = new();

    [JsonPropertyName("maxLevel")]
    public int MaxLevel { get; set; }
}
