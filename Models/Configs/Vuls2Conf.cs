using System.Text.Json.Serialization;

namespace VulsManager.Models.Configs;

public class Vuls2Conf
{
    [JsonPropertyName("Repository")]
    public string Repository { get; set; } = string.Empty;

    [JsonPropertyName("Digest")]
    public string? Digest { get; set; }

    [JsonPropertyName("Path")]
    public string Path { get; set; } = string.Empty;

    [JsonPropertyName("SkipUpdate")]
    public bool SkipUpdate { get; set; }
}
