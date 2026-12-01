using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class LibraryFixedIn
{
    [JsonPropertyName("key")]
    public string? Key { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("version")]
    public string? Version { get; set; }

    [JsonPropertyName("fixedIn")]
    public string? FixedIn { get; set; }

    [JsonPropertyName("path")]
    public string? Path { get; set; }
}
