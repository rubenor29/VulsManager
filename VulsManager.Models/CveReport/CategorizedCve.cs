using System.Text.Json.Serialization;
using VulsManager.Models.VulnInfos;

namespace VulsManager.Models.CveReport;

public class CategorizedCve(
    string Id,
    VulnInfo Vuln,
    Severity Severity,
    double? Score,
    string Source,
    CvssVersion CvssVersion,
    string? Description
)
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = Id;

    [JsonPropertyName("vuln")]
    public VulnInfo Vuln { get; set; } = Vuln;

    [JsonPropertyName("severity")]
    public Severity Severity { get; set; } = Severity;

    [JsonPropertyName("score")]
    public double? Score { get; set; } = Score;

    [JsonPropertyName("source")]
    public string Source { get; set; } = Source;

    [JsonPropertyName("cvssVersion")]
    public CvssVersion CvssVersion { get; set; } = CvssVersion;

    [JsonPropertyName("description")]
    public string? Description { get; set; } = Description;
}
