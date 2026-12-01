using System.Text.Json.Serialization;

namespace VulsManager.Models.ScanResults;

public class WindowsKB
{
    [JsonPropertyName("applied")]
    public List<string>? Applied { get; set; }

    [JsonPropertyName("unapplied")]
    public List<string>? Unapplied { get; set; }
}
