using System.Text.Json.Serialization;

namespace NSA.Network.Core.Splatnet3.Common.Equipment;

public class PlayControlOption
{
    [JsonPropertyName("cameraSpeedGyro")]
    public double CameraSpeedGyro { get; set; }

    [JsonPropertyName("cameraSpeedStick")]
    public double CameraSpeedStick { get; set; }

    [JsonPropertyName("isEnableGyro")]
    public bool IsEnableGyro { get; set; }

    [JsonPropertyName("isReverseLr")]
    public bool IsReverseLr { get; set; }

    [JsonPropertyName("isReverseUd")]
    public bool IsReverseUd { get; set; }
}
