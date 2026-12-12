using System.Text.Json.Serialization;
using VulsManager.Models.CveReport;
using VulsManager.Models.Github;
using VulsManager.Models.Library;
using VulsManager.Models.Packages;
using VulsManager.Models.VulnInfos;
using VulsManager.Models.WordPress;

namespace VulsManager.Models.ScanResults;

public record ScanResult
{
    [JsonPropertyName("jsonVersion")]
    public int JsonVersion { get; set; }

    [JsonPropertyName("lang")]
    public string Lang { get; set; } = string.Empty;

    [JsonPropertyName("serverUUID")]
    public string ServerUuid { get; set; } = string.Empty;

    [JsonPropertyName("serverName")]
    public string ServerName { get; set; } = string.Empty;

    [JsonPropertyName("family")]
    public string Family { get; set; } = string.Empty;

    [JsonPropertyName("release")]
    public string Release { get; set; } = string.Empty;

    [JsonPropertyName("container")]
    public Container Container { get; set; } = null!;

    [JsonPropertyName("platform")]
    public Platform Platform { get; set; } = null!;

    [JsonPropertyName("ipv4Addrs")]
    public List<string>? Ipv4Addrs { get; set; }

    [JsonPropertyName("ipv6Addrs")]
    public List<string>? Ipv6Addrs { get; set; }

    [JsonPropertyName("ipsIdentifiers")]
    public Dictionary<string, string>? IpsIdentifiers { get; set; }

    [JsonPropertyName("scannedAt")]
    public DateTimeOffset ScannedAt { get; set; }

    [JsonPropertyName("scanMode")]
    public string ScanMode { get; set; } = string.Empty;

    [JsonPropertyName("scannedVersion")]
    public string ScannedVersion { get; set; } = string.Empty;

    [JsonPropertyName("scannedRevision")]
    public string ScannedRevision { get; set; } = string.Empty;

    [JsonPropertyName("scannedBy")]
    public string ScannedBy { get; set; } = string.Empty;

    [JsonPropertyName("scannedVia")]
    public string ScannedVia { get; set; } = string.Empty;

    [JsonPropertyName("scannedIpv4Addrs")]
    public List<string>? ScannedIpv4Addrs { get; set; }

    [JsonPropertyName("scannedIpv6Addrs")]
    public List<string>? ScannedIpv6Addrs { get; set; }

    [JsonPropertyName("reportedAt")]
    public DateTimeOffset ReportedAt { get; set; }

    [JsonPropertyName("reportedVersion")]
    public string ReportedVersion { get; set; } = string.Empty;

    [JsonPropertyName("reportedRevision")]
    public string ReportedRevision { get; set; } = string.Empty;

    [JsonPropertyName("reportedBy")]
    public string ReportedBy { get; set; } = string.Empty;

    [JsonPropertyName("errors")]
    public List<string> Errors { get; set; } = [];

    [JsonPropertyName("warnings")]
    public List<string> Warnings { get; set; } = [];

    [JsonPropertyName("scannedCves")]
    public Dictionary<string, VulnInfo> ScannedCves { get; set; } = null!;

    [JsonPropertyName("runningKernel")]
    public Kernel RunningKernel { get; set; } = null!;

    [JsonPropertyName("packages")]
    public Dictionary<string, Package> Packages { get; set; } = null!;

    [JsonPropertyName("SrcPackages")]
    public Dictionary<string, SrcPackage> SrcPackages { get; set; } = null!;

    [JsonPropertyName("enabledDnfModules")]
    public List<string>? EnabledDnfModules { get; set; }

    [JsonPropertyName("WordPressPackages")]
    public List<WpPackage> WordPressPackages { get; set; } = null!;

    [JsonPropertyName("gitHubManifests")]
    public Dictionary<string, DependencyGraphManifest> GitHubManifests { get; set; } = null!;

    [JsonPropertyName("libraries")]
    public List<LibraryScanner> LibraryScanners { get; set; } = null!;

    [JsonPropertyName("windowsKB")]
    public WindowsKB? WindowsKB { get; set; }

    [JsonPropertyName("cweDict")]
    public Dictionary<string, CweDictEntry> CweDict { get; set; } = null!;

    [JsonPropertyName("capecDict")]
    public Dictionary<string, CapecDictEntry> CapecDict { get; set; } = null!;

    [JsonPropertyName("attackDict")]
    public Dictionary<string, AttackDictEntry> AttackDict { get; set; } = null!;

    [JsonPropertyName("Optional")]
    public Dictionary<string, object?>? Optional { get; set; }

    [JsonPropertyName("config")]
    public ScanResultConfig Config { get; set; } = null!;
}
