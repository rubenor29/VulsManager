using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class Metasploit
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("URLs")]
    public List<string>? Urls { get; set; }
}
