using System.Text.Json.Serialization;

namespace VulsManager.Models.ScanResults;

public class Platform
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("instanceID")]
    public string InstanceId { get; set; } = string.Empty;
}
