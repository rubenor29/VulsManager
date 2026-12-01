using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class PackageFixStatus
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("notFixedYet")]
    public bool? NotFixedYet { get; set; }

    [JsonPropertyName("fixState")]
    public string? FixState { get; set; }

    [JsonPropertyName("fixedIn")]
    public string? FixedIn { get; set; }
}
