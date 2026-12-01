using System.Text.Json.Serialization;

namespace VulsManager.Models.CveContents;

public class Cpe
{
    [JsonPropertyName("uri")]
    public string Uri { get; set; } = string.Empty;

    [JsonPropertyName("formattedString")]
    public string FormattedString { get; set; } = string.Empty;
}
