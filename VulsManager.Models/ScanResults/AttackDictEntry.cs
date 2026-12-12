using System.Text.Json.Serialization;

namespace VulsManager.Models.ScanResults;

public class AttackDictEntry
{
    [JsonPropertyName("attackID")]
    public string AttackId { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("platforms")]
    public List<string>? Platforms { get; set; }
}

