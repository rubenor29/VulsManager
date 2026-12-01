using System.Text.Json.Serialization;
using VulsManager.Models.CveContents;

namespace VulsManager.Models.VulnInfos;

public class VulnInfo
{
    [JsonPropertyName("cveID")]
    public string? CveId { get; set; }

    [JsonPropertyName("confidences")]
    public List<Confidence>? Confidences { get; set; }

    [JsonPropertyName("affectedPackages")]
    public List<PackageFixStatus>? AffectedPackages { get; set; }

    [JsonPropertyName("distroAdvisories")]
    public List<DistroAdvisory>? DistroAdvisories { get; set; }

    [JsonPropertyName("cveContents")]
    public Dictionary<string, List<CveContent>>? CveContents { get; set; }

    [JsonPropertyName("exploits")]
    public List<Exploit>? Exploits { get; set; }

    [JsonPropertyName("metasploits")]
    public List<Metasploit>? Metasploits { get; set; }

    [JsonPropertyName("mitigations")]
    public List<Mitigation>? Mitigations { get; set; }

    [JsonPropertyName("kevs")]
    public List<Kev>? Kevs { get; set; }

    [JsonPropertyName("ctis")]
    public List<string>? Ctis { get; set; }

    [JsonPropertyName("alertDict")]
    public AlertDict? AlertDict { get; set; }

    [JsonPropertyName("cpeURIs")]
    public List<string>? CpeUris { get; set; }

    [JsonPropertyName("gitHubSecurityAlerts")]
    public List<GitHubSecurityAlert>? GitHubSecurityAlerts { get; set; }

    [JsonPropertyName("wpPackageFixStats")]
    public List<WpPackageFixStatus>? WpPackageFixStats { get; set; }

    [JsonPropertyName("libraryFixedIns")]
    public List<LibraryFixedIn>? LibraryFixedIns { get; set; }

    [JsonPropertyName("windowsKBFixedIns")]
    public List<string>? WindowsKbFixedIns { get; set; }

    [JsonPropertyName("vulnType")]
    public string? VulnType { get; set; }

    [JsonPropertyName("diffStatus")]
    public string? DiffStatus { get; set; }
}
