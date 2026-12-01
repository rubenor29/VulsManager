using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class WpPackageFixStatus
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("fixedIn")]
    public string? FixedIn { get; set; }
}
