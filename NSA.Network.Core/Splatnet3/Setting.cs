using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using NSA.Network.Core.Splatnet3.Common.Players;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3;

public class Setting : GraphQuery<SettingVariables>
{
    public override string RequestHash => "8473b5eb2c2048f74eb48b0d3e9779f44febcf3477479625b4dc23449940206b";

    public required override SettingVariables Variables { get; init; }
}

public class SettingVariables
{
    [JsonPropertyName("naCountry")]
    public required string NaCountry { get; set; }
}

public class SettingResponse : GraphQLResponse<SettingData>
{
}

public class SettingData
{
    [JsonPropertyName("currentPlayer")]
    public FestCurrentPlayer CurrentPlayer { get; set; } = new();

    [JsonPropertyName("expansionPassUrl")]
    public string ExpansionPassUrl { get; set; } = string.Empty;
}
