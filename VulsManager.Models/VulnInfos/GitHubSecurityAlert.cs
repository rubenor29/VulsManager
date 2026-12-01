using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class GitHubSecurityAlert
{
    [JsonPropertyName("repository")]
    public string Repository { get; set; } = string.Empty;

    [JsonPropertyName("package")]
    public GsaVulnerablePackage Package { get; set; } = null!;

    [JsonPropertyName("fixedIn")]
    public string FixedIn { get; set; } = string.Empty;

    [JsonPropertyName("affectedRange")]
    public string AffectedRange { get; set; } = string.Empty;

    [JsonPropertyName("dismissed")]
    public bool Dismissed { get; set; }

    [JsonPropertyName("dismissedAt")]
    public DateTimeOffset DismissedAt { get; set; }

    [JsonPropertyName("dismissReason")]
    public string DismissReason { get; set; } = string.Empty;
}
