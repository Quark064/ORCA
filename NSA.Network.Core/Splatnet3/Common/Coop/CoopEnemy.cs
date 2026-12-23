using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Coop;

public class CoopBossSummary
{
    [JsonPropertyName("boss")]
    public CoopEnemySummary Boss { get; set; } = new();

    [JsonPropertyName("hasDefeatBoss")]
    public bool HasDefeatBoss { get; set; }
}

public class CoopEnemySummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class CoopEnemyWithId : CoopEnemySummary
{
    [JsonPropertyName("coopEnemyId")]
    public int CoopEnemyId { get; set; }
}

public class CoopRecordEnemy : CoopEnemyWithId
{
    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();
}
