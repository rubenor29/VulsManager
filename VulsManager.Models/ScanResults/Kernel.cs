using System.Text.Json.Serialization;

namespace VulsManager.Models.ScanResults;

public class Kernel
{
    [JsonPropertyName("release")]
    public string Release { get; set; } = string.Empty;

    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;

    [JsonPropertyName("rebootRequired")]
    public bool RebootRequired { get; set; }
}
