using System.Text.Json.Serialization;

namespace VulsManager.Models.Configs;

public class ContainerSetting
{
    [JsonPropertyName("cpes")]
    public List<string>? Cpes { get; set; }

    [JsonPropertyName("owaspDCXMLPath")]
    public string? OwaspDcxmlPath { get; set; }

    [JsonPropertyName("ignorePkgsRegexp")]
    public List<string>? IgnorePkgsRegexp { get; set; }

    [JsonPropertyName("ignoreCves")]
    public List<string>? IgnoreCves { get; set; }
}
