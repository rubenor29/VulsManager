using System.Text.Json.Serialization;
using VulsManager.Models.Configs;

namespace VulsManager.Models.ScanResults;

public class ScanResultConfig
{
    [JsonPropertyName("scan")]
    public Config Scan { get; set; } = null!;

    [JsonPropertyName("report")]
    public Config Report { get; set; } = null!;
}
