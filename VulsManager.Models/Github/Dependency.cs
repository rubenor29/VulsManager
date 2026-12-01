using System.Text.Json.Serialization;

namespace VulsManager.Models.Github;

public class Dependency
{
    [JsonPropertyName("packageName")]
    public string PackageName { get; set; } = string.Empty;

    [JsonPropertyName("requirements")]
    public string Requirements { get; set; } = string.Empty;

    [JsonPropertyName("purl")]
    public string Purl { get; set; } = string.Empty;
}
