using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class Mitigation
{
    [JsonPropertyName("cveContentType")]
    public string? CveContentType { get; set; }

    [JsonPropertyName("mitigation")]
    public string? MitigationText { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}
