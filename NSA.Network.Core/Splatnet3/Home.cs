using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Enums;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Resources;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3;

public class Home : GraphQuery<HomeVariables>
{
    public override string RequestHash => "51fc56bbf006caf37728914aa8bc0e2c86a80cf195b4d4027d6822a3623098a8";

    public required override HomeVariables Variables { get; init; }
}

public class HomeVariables
{
    [JsonPropertyName("naCountry")]
    public required string NaCountry { get; set; }
}

public class HomeResponse : GraphQLResponse<HomeData>
{
}

public class HomeData
{
    [JsonPropertyName("banners")]
    public List<Banner> Banners { get; set; } = [];

    [JsonPropertyName("currentPlayer")]
    public HomeCurrentPlayer CurrentPlayer { get; set; } = new();

    [JsonPropertyName("footerMessages")]
    public List<HomeFooterMessage> FooterMessages { get; set; } = [];

    [JsonPropertyName("friends")]
    public CountedNodeList<FriendSummary> Friends { get; set; } = new();
}

public class WeaponIcon
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("image")]
    public Image Image { get; set; } = new();
}

public class HomeCurrentPlayer
{
    [JsonPropertyName("weapon")]
    public WeaponIcon Weapon { get; set; } = new();
}

public class FriendSummary
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("nickname")]
    public string Nickname { get; set; } = string.Empty;

    [JsonPropertyName("userIcon")]
    public SizedImage UserIcon { get; set; } = new();
}

public class Banner
{
    [JsonPropertyName("image")]
    public SizedImage Image { get; set; } = new();

    [JsonPropertyName("jumpTo")]
    public string JumpTo { get; set; } = string.Empty;

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;
}

public class HomeFooterMessage
{
    [JsonPropertyName("__typename")]
    public string TypeName { get; set; } = string.Empty;

    [JsonPropertyName("bigRunState")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public CoopBigRunState? BigRunState { get; set; }

    [JsonPropertyName("festState")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public FestState? FestState { get; set; }

    [JsonPropertyName("festTitle")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? FestTitle { get; set; }

    [JsonPropertyName("leagueMatchName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? LeagueMatchName { get; set; }

    [JsonPropertyName("seasonName")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SeasonName { get; set; }
}
