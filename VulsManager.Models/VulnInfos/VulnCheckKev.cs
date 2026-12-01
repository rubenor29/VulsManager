using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class VulnCheckKev
{
    [JsonPropertyName("xdb")]
    public List<VulnCheckXdb>? Xdb { get; set; }

    [JsonPropertyName("reported_exploitation")]
    public List<VulnCheckReportedExploitation>? ReportedExploitation { get; set; }
}
