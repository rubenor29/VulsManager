using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class GsaVulnerablePackage
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("ecosystem")]
    public string Ecosystem { get; set; } = string.Empty;

    [JsonPropertyName("manifestFilename")]
    public string ManifestFilename { get; set; } = string.Empty;

    [JsonPropertyName("manifestPath")]
    public string ManifestPath { get; set; } = string.Empty;

    [JsonPropertyName("requirements")]
    public string Requirements { get; set; } = string.Empty;
}
