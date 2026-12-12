using System.Text.Json.Serialization;

namespace VulsManager.Models.ScanResults;

public class CapecDictEntry
{
    [JsonPropertyName("capecID")]
    public string CapecId { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string? Name { get; set; }
}

