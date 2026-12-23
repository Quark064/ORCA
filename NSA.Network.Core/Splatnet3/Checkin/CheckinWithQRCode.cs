using NSA.Network.Core.Api;
using NSA.Network.Core.Splatnet3.Common.Checkin;
using NSA.Network.Core.Splatnet3.Common.GraphQL;
using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Checkin;

public class CheckinWithQRCode : GraphQuery<CheckinWithQRCodeVariables>
{
    public override string RequestHash => "b9a6f95611387d59c38902e41ea9506edd3ec139650c92e150fd337156b9edc6";

    public required override CheckinWithQRCodeVariables Variables { get; init; }
}

public class CheckinWithQRCodeVariables
{
    [JsonPropertyName("checkinEventId")]
    public required string CheckinEventId { get; set; }
}

public class CheckinWithQRCodeResponse : GraphQLResponse<CheckinWithQRCodeData>
{
}

public class CheckinWithQRCodeData
{
    [JsonPropertyName("createCheckinHistory")]
    public CreateCheckinHistoryPayload CreateCheckinHistory { get; set; } = new();
}

public class CreateCheckinHistoryPayload
{
    [JsonPropertyName("event")]
    public CheckinHistory? Event { get; set; }

    [JsonPropertyName("userErrors")]
    public List<UserErrorCode>? UserErrors { get; set; }
}
