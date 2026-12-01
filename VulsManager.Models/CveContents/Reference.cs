using System.Text.Json.Serialization;

namespace VulsManager.Models.CveContents;

public class Reference
{
    [JsonPropertyName("link")]
    public string? Link { get; set; }

    [JsonPropertyName("source")]
    public string? Source { get; set; }

    [JsonPropertyName("refID")]
    public string? RefId { get; set; }

    [JsonPropertyName("tags")]
    public List<string>? Tags { get; set; }
}
