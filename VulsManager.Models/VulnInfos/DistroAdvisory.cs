using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class DistroAdvisory
{
    [JsonPropertyName("advisoryID")]
    public string AdvisoryId { get; set; } = string.Empty;

    [JsonPropertyName("severity")]
    public string Severity { get; set; } = string.Empty;

    [JsonPropertyName("issued")]
    public DateTimeOffset Issued { get; set; }

    [JsonPropertyName("updated")]
    public DateTimeOffset Updated { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;
}
