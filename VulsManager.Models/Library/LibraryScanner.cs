using System.Text.Json.Serialization;

namespace VulsManager.Models.Library;

public class LibraryScanner
{
    [JsonPropertyName("Type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("Libs")]
    public List<Library> Libs { get; set; } = [];

    [JsonPropertyName("path")]
    public string? LockfilePath { get; set; }
}
