using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Coop;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Coop;

public class CoopHistoryDetail : GraphQuery<CoopHistoryDetailVariables>
{
    public override string RequestHash => "f2d55873a9281213ae27edc171e2b19131b3021a2ae263757543cdd3bf015cc8";

    public required override CoopHistoryDetailVariables Variables { get; init; }
}

public class CoopHistoryDetailVariables
{
    [JsonPropertyName("coopHistoryDetailId")]
    public required string CoopHistoryDetailId { get; set; }
}

public class CoopHistoryDetailResponse : GraphQLResponse<CoopHistoryDetailData>
{
}

public class CoopHistoryDetailData
{
    [JsonPropertyName("coopHistoryDetail")]
    public CoopMatch? CoopHistoryDetail { get; set; }
}

public class CoopMatch : CoopMatchPager
{
    [JsonPropertyName("afterGrade")]
    public CoopGrade? AfterGrade { get; set; }

    [JsonPropertyName("afterGradePoint")]
    public int? AfterGradePoint { get; set; }

    [JsonPropertyName("boss")]
    public CoopEnemyWithId? Boss { get; set; }

    [JsonPropertyName("bossResult")]
    public CoopBossResult? BossResult { get; set; }

    [JsonPropertyName("bossResults")]
    public List<CoopBossResult>? BossResults { get; set; }

    [JsonPropertyName("coopStage")]
    public CoopStage CoopStage { get; set; } = new();

    [JsonPropertyName("dangerRate")]
    public double DangerRate { get; set; }

    [JsonPropertyName("enemyResults")]
    public List<CoopEnemyResult> EnemyResults { get; set; } = [];

    [JsonPropertyName("jobBonus")]
    public int? JobBonus { get; set; }

    [JsonPropertyName("jobPoint")]
    public int? JobPoint { get; set; }

    [JsonPropertyName("jobRate")]
    public double? JobRate { get; set; }

    [JsonPropertyName("jobScore")]
    public int? JobScore { get; set; }

    [JsonPropertyName("memberResults")]
    public List<CoopPlayerResult> MemberResults { get; set; } = [];

    [JsonPropertyName("myResult")]
    public CoopPlayerResult MyResult { get; set; } = new();

    [JsonPropertyName("playedTime")]
    public string PlayedTime { get; set; } = string.Empty;

    [JsonPropertyName("resultWave")]
    public int ResultWave { get; set; }

    [JsonPropertyName("rule")]
    public CoopRule Rule { get; set; }

    [JsonPropertyName("scale")]
    public CoopScale? Scale { get; set; }

    [JsonPropertyName("scenarioCode")]
    public string? ScenarioCode { get; set; }

    [JsonPropertyName("smellMeter")]
    public int? SmellMeter { get; set; }

    [JsonPropertyName("waveResults")]
    public List<CoopWaveResult> WaveResults { get; set; } = [];

    [JsonPropertyName("weapons")]
    public List<CoopSupplyWeapon> Weapons { get; set; } = [];
}

public class CoopBossResult
{
    [JsonPropertyName("boss")]
    public CoopEnemy Boss { get; set; } = new();

    [JsonPropertyName("hasDefeatBoss")]
    public bool HasDefeatBoss { get; set; }
}

public class CoopEnemy : CoopEnemySummary
{
    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();
}

public class CoopEnemyResult
{
    [JsonPropertyName("defeatCount")]
    public int DefeatCount { get; set; }

    [JsonPropertyName("enemy")]
    public CoopEnemy Enemy { get; set; } = new();

    [JsonPropertyName("popCount")]
    public int PopCount { get; set; }

    [JsonPropertyName("teamDefeatCount")]
    public int TeamDefeatCount { get; set; }
}

public class CoopPlayerResult
{
    [JsonPropertyName("defeatEnemyCount")]
    public int DefeatEnemyCount { get; set; }

    [JsonPropertyName("deliverCount")]
    public int DeliverCount { get; set; }

    [JsonPropertyName("goldenAssistCount")]
    public int GoldenAssistCount { get; set; }

    [JsonPropertyName("goldenDeliverCount")]
    public int GoldenDeliverCount { get; set; }

    [JsonPropertyName("player")]
    public CoopPlayer Player { get; set; } = new();

    [JsonPropertyName("rescueCount")]
    public int RescueCount { get; set; }

    [JsonPropertyName("rescuedCount")]
    public int RescuedCount { get; set; }

    [JsonPropertyName("specialWeapon")]
    public CoopSupplySpecialWeapon? SpecialWeapon { get; set; }

    [JsonPropertyName("weapons")]
    public List<CoopSupplyWeapon> Weapons { get; set; } = [];
}

public class CoopPlayer
{
    [JsonPropertyName("__isPlayer")]
    public string IsPlayer { get; set; } = string.Empty;

    [JsonPropertyName("byname")]
    public string Byname { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("nameId")]
    public string NameId { get; set; } = string.Empty;

    [JsonPropertyName("nameplate")]
    public Nameplate Nameplate { get; set; } = new();

    [JsonPropertyName("species")]
    public Species Species { get; set; }

    [JsonPropertyName("uniform")]
    public CoopUniform Uniform { get; set; } = new();
}

public class CoopUniform
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class CoopSupplySpecialWeapon
{
    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("weaponId")]
    public int WeaponId { get; set; }
}

public class CoopWaveResult
{
    [JsonPropertyName("deliverNorm")]
    public int? DeliverNorm { get; set; }

    [JsonPropertyName("eventWave")]
    public CoopEventWave? EventWave { get; set; }

    [JsonPropertyName("goldenPopCount")]
    public int GoldenPopCount { get; set; }

    [JsonPropertyName("specialWeapons")]
    public List<SpecialWeapon> SpecialWeapons { get; set; } = [];

    [JsonPropertyName("teamDeliverCount")]
    public int? TeamDeliverCount { get; set; }

    [JsonPropertyName("waterLevel")]
    public int WaterLevel { get; set; }

    [JsonPropertyName("waveNumber")]
    public int WaveNumber { get; set; }
}

public class CoopEventWave
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
