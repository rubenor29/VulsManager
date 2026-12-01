using System.Text.Json.Serialization;

namespace VulsManager.Models.CveContents;

public class Ssvc
{
    [JsonPropertyName("exploitation")]
    public string? Exploitation { get; set; }

    [JsonPropertyName("automatable")]
    public string? Automatable { get; set; }

    [JsonPropertyName("technical_impact")]
    public string? TechnicalImpact { get; set; }
}
