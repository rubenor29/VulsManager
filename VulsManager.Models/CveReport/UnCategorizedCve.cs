using System.Text.Json.Serialization;
using VulsManager.Models.VulnInfos;

namespace VulsManager.Models.CveReport;

public class UnCategorizedCve(string Id, VulnInfo Vuln)
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = Id;

    [JsonPropertyName("vuln")]
    public VulnInfo Vuln { get; set; } = Vuln;
}
