using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class Alert
{
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("team")]
    public string? Team { get; set; }
}
