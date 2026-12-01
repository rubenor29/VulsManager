using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class Confidence
{
    [JsonPropertyName("score")]
    public int Score { get; set; }

    [JsonPropertyName("detectionMethod")]
    public string DetectionMethod { get; set; } = string.Empty;
}
