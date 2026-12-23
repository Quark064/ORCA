using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Battles;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.Equipment;
using NSA.Network.Core.Splatnet3.Common.Events;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Battles;

public class VsHistoryDetail : GraphQuery<VsHistoryDetailVariables>
{
    public override string RequestHash => "94faa2ff992222d11ced55e0f349920a82ac50f414ae33c83d1d1c9d8161c5dd";

    public required override VsHistoryDetailVariables Variables { get; init; }
}

public class VsHistoryDetailVariables
{
    [JsonPropertyName("vsResultId")]
    public required string VsResultId { get; set; }
}

public class VsHistoryDetailResponse : GraphQLResponse<VsHistoryDetailData>
{
}

public class VsHistoryDetailData
{
    [JsonPropertyName("vsHistoryDetail")]
    public BattleDetails? VsHistoryDetail { get; set; }
}

public class BattleDetails : BattlePager
{
    [JsonPropertyName("awards")]
    public List<Award> Awards { get; set; } = [];

    [JsonPropertyName("bankaraMatch")]
    public BankaraMatchHistory? BankaraMatch { get; set; }

    [JsonPropertyName("duration")]
    public int Duration { get; set; }

    [JsonPropertyName("festMatch")]
    public FestMatchHistory? FestMatch { get; set; }

    [JsonPropertyName("judgement")]
    public Judgement Judgement { get; set; }

    [JsonPropertyName("knockout")]
    public JudgementKnockout? Knockout { get; set; }

    [JsonPropertyName("leagueMatch")]
    public LeagueMatchHistory? LeagueMatch { get; set; }

    [JsonPropertyName("myTeam")]
    public PlayerBattleTeam MyTeam { get; set; } = new();

    [JsonPropertyName("otherTeams")]
    public List<BattleTeam> OtherTeams { get; set; } = [];

    [JsonPropertyName("playedTime")]
    public string PlayedTime { get; set; } = string.Empty;

    [JsonPropertyName("player")]
    public BattlePlayerProfile Player { get; set; } = new();

    [JsonPropertyName("vsMode")]
    public VsModeSummary VsMode { get; set; } = new();

    [JsonPropertyName("vsRule")]
    public VsRule VsRule { get; set; } = new();

    [JsonPropertyName("vsStage")]
    public VsStage VsStage { get; set; } = new();

    [JsonPropertyName("xMatch")]
    public XMatchHistory? XMatch { get; set; }
}

public class BankaraMatchHistory
{
    [JsonPropertyName("bankaraPower")]
    public BankaraMatchPower BankaraPower { get; set; } = new();

    [JsonPropertyName("earnedUdemaePoint")]
    public int? EarnedUdemaePoint { get; set; }

    [JsonPropertyName("mode")]
    public BankaraMatchMode Mode { get; set; }

    [JsonPropertyName("weaponPower")]
    public double? WeaponPower { get; set; }
}

public class PlayerBattleTeam : BattleTeam
{
    [JsonPropertyName("festUniformBonusRate")]
    public double? FestUniformBonusRate { get; set; }
}

public class BattleTeam
{
    [JsonPropertyName("color")]
    public Color Color { get; set; } = new();

    [JsonPropertyName("festStreakWinCount")]
    public int? FestStreakWinCount { get; set; }

    [JsonPropertyName("festTeamName")]
    public string? FestTeamName { get; set; }

    [JsonPropertyName("festUniformName")]
    public string? FestUniformName { get; set; }

    [JsonPropertyName("judgement")]
    public Judgement? Judgement { get; set; }

    [JsonPropertyName("order")]
    public int Order { get; set; }

    [JsonPropertyName("players")]
    public List<BattlePlayer> Players { get; set; } = [];

    [JsonPropertyName("result")]
    public BattleTeamResult? Result { get; set; }

    [JsonPropertyName("tricolorRole")]
    public TricolourRole? TricolorRole { get; set; }
}

public class BattleTeamResult
{
    [JsonPropertyName("noroshi")]
    public int? Noroshi { get; set; }

    [JsonPropertyName("paintRatio")]
    public double? PaintRatio { get; set; }

    [JsonPropertyName("score")]
    public int? Score { get; set; }
}

public class BattlePlayer
{
    [JsonPropertyName("__isPlayer")]
    public string IsPlayer { get; set; } = string.Empty;

    [JsonPropertyName("byname")]
    public string Byname { get; set; } = string.Empty;

    [JsonPropertyName("callSign")]
    public CallSign CallSign { get; set; } = new();

    [JsonPropertyName("clothingGear")]
    public BattleGear ClothingGear { get; set; } = new();

    [JsonPropertyName("crown")]
    public bool Crown { get; set; }

    [JsonPropertyName("festDragonCert")]
    public FestDragonCert FestDragonCert { get; set; }

    [JsonPropertyName("headGear")]
    public BattleGear HeadGear { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("isMyself")]
    public bool IsMyself { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("nameId")]
    public string NameId { get; set; } = string.Empty;

    [JsonPropertyName("nameplate")]
    public Nameplate Nameplate { get; set; } = new();

    [JsonPropertyName("paint")]
    public int Paint { get; set; }

    [JsonPropertyName("result")]
    public VsPlayerResult? Result { get; set; }

    [JsonPropertyName("shoesGear")]
    public BattleGear ShoesGear { get; set; } = new();

    [JsonPropertyName("species")]
    public Species Species { get; set; }

    [JsonPropertyName("weapon")]
    public BattleWeapon Weapon { get; set; } = new();
}

public class CallSign
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class BattlePlayerProfile
{
    [JsonPropertyName("__isPlayer")]
    public string IsPlayer { get; set; } = string.Empty;

    [JsonPropertyName("byname")]
    public string Byname { get; set; } = string.Empty;

    [JsonPropertyName("clothingGear")]
    public PlayerGear ClothingGear { get; set; } = new();

    [JsonPropertyName("headGear")]
    public PlayerGear HeadGear { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("nameId")]
    public string NameId { get; set; } = string.Empty;

    [JsonPropertyName("nameplate")]
    public Nameplate Nameplate { get; set; } = new();

    [JsonPropertyName("paint")]
    public int Paint { get; set; }

    [JsonPropertyName("shoesGear")]
    public PlayerGear ShoesGear { get; set; } = new();
}

public class BattleWeapon : WeaponSummary
{
    [JsonPropertyName("image2d")]
    public Image Image2d { get; set; } = new();

    [JsonPropertyName("image2dThumbnail")]
    public Image Image2dThumbnail { get; set; } = new();

    [JsonPropertyName("image3d")]
    public Image Image3d { get; set; } = new();

    [JsonPropertyName("image3dThumbnail")]
    public Image Image3dThumbnail { get; set; } = new();

    [JsonPropertyName("specialWeapon")]
    public BattleSpecialWeapon SpecialWeapon { get; set; } = new();

    [JsonPropertyName("subWeapon")]
    public SubWeapon SubWeapon { get; set; } = new();
}

public class BattleSpecialWeapon : SpecialWeapon
{
    [JsonPropertyName("maskingImage")]
    public MaskingImage MaskingImage { get; set; } = new();
}

public class BattleGear
{
    [JsonPropertyName("__isGear")]
    public string IsGear { get; set; } = string.Empty;

    [JsonPropertyName("additionalGearPowers")]
    public List<GearPower> AdditionalGearPowers { get; set; } = [];

    [JsonPropertyName("brand")]
    public ShopBrand Brand { get; set; } = new();

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("originalImage")]
    public Image OriginalImage { get; set; } = new();

    [JsonPropertyName("primaryGearPower")]
    public GearPower PrimaryGearPower { get; set; } = new();

    [JsonPropertyName("thumbnailImage")]
    public Image ThumbnailImage { get; set; } = new();
}

public class PlayerGear : GearSummary
{
    [JsonPropertyName("__isGear")]
    public string IsGear { get; set; } = string.Empty;

    [JsonPropertyName("brand")]
    public ShopBrand Brand { get; set; } = new();

    [JsonPropertyName("originalImage")]
    public Image OriginalImage { get; set; } = new();
}

public class Award
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("rank")]
    public AwardRank Rank { get; set; }
}

public class LeagueMatchHistory
{
    [JsonPropertyName("leagueMatchEvent")]
    public LeagueMatchEventSummary? LeagueMatchEvent { get; set; }

    [JsonPropertyName("myLeaguePower")]
    public double? MyLeaguePower { get; set; }
}

public class BankaraMatchPower
{
    [JsonPropertyName("power")]
    public double? Power { get; set; }
}

public class FestMatchHistory
{
    [JsonPropertyName("conchShell")]
    public int? ConchShell { get; set; }

    [JsonPropertyName("contribution")]
    public int Contribution { get; set; }

    [JsonPropertyName("dragonMatchType")]
    public DragonMatchType DragonMatchType { get; set; }

    [JsonPropertyName("jewel")]
    public int Jewel { get; set; }

    [JsonPropertyName("myFestPower")]
    public double? MyFestPower { get; set; }
}

public class VsPlayerResult
{
    [JsonPropertyName("assist")]
    public int Assist { get; set; }

    [JsonPropertyName("death")]
    public int Death { get; set; }

    [JsonPropertyName("kill")]
    public int Kill { get; set; }

    [JsonPropertyName("noroshiTry")]
    public int? NoroshiTry { get; set; }

    [JsonPropertyName("special")]
    public int Special { get; set; }
}

public class XMatchHistory
{
    [JsonPropertyName("lastXPower")]
    public double? LastXPower { get; set; }
}
