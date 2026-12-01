using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class AlertDict
{
    [JsonPropertyName("cisa")]
    public List<Alert> Cisa { get; set; } = [];

    [JsonPropertyName("jpcert")]
    public List<Alert> Jpcert { get; set; } = [];

    [JsonPropertyName("uscert")]
    public List<Alert> Uscert { get; set; } = [];
}
