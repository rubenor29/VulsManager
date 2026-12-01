using System.Text.Json.Serialization;

namespace VulsManager.Models.Configs;

public class ServerInfo
{
    [JsonPropertyName("serverName")]
    public string? ServerName { get; set; }

    [JsonPropertyName("user")]
    public string? User { get; set; }

    [JsonPropertyName("host")]
    public string? Host { get; set; }

    [JsonPropertyName("ignoreIPAddresses")]
    public List<string>? IgnoreIpAddresses { get; set; }

    [JsonPropertyName("jumpServer")]
    public List<string>? JumpServer { get; set; }

    [JsonPropertyName("port")]
    public string? Port { get; set; }

    [JsonPropertyName("sshConfigPath")]
    public string? SshConfigPath { get; set; }

    [JsonPropertyName("keyPath")]
    public string? KeyPath { get; set; }

    [JsonPropertyName("cpeNames")]
    public List<string>? CpeNames { get; set; }

    [JsonPropertyName("scanMode")]
    public List<string>? ScanMode { get; set; }

    [JsonPropertyName("scanModules")]
    public List<string>? ScanModules { get; set; }

    [JsonPropertyName("owaspDCXMLPath")]
    public string? OwaspDcxmlPath { get; set; }

    [JsonPropertyName("containersOnly")]
    public bool? ContainersOnly { get; set; }

    [JsonPropertyName("containersIncluded")]
    public List<string>? ContainersIncluded { get; set; }

    [JsonPropertyName("containersExcluded")]
    public List<string>? ContainersExcluded { get; set; }

    [JsonPropertyName("containerType")]
    public string? ContainerType { get; set; }

    [JsonPropertyName("containers")]
    public Dictionary<string, ContainerSetting>? Containers { get; set; }

    [JsonPropertyName("ignoreCves")]
    public List<string>? IgnoreCves { get; set; }

    [JsonPropertyName("ignorePkgsRegexp")]
    public List<string>? IgnorePkgsRegexp { get; set; }

    [JsonPropertyName("uuids")]
    public Dictionary<string, string>? Uuids { get; set; }

    [JsonPropertyName("memo")]
    public string? Memo { get; set; }

    [JsonPropertyName("enablerepo")]
    public List<string>? Enablerepo { get; set; }

    [JsonPropertyName("disablerepo")]
    public List<string>? Disablerepo { get; set; }

    [JsonPropertyName("optional")]
    public Dictionary<string, object?>? Optional { get; set; }

    [JsonPropertyName("lockfiles")]
    public List<string>? Lockfiles { get; set; }

    [JsonPropertyName("findLock")]
    public bool? FindLock { get; set; }

    [JsonPropertyName("findLockDirs")]
    public List<string>? FindLockDirs { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("ignoredJSONKeys")]
    public List<string>? IgnoredJsonKeys { get; set; }

    [JsonPropertyName("wordpress")]
    public WordPressConf? WordPress { get; set; }

    [JsonPropertyName("portscan")]
    public PortScanConf? PortScan { get; set; }

    [JsonPropertyName("windows")]
    public WindowsConf? Windows { get; set; }

    [JsonPropertyName("ipv4Addrs")]
    public List<string>? Ipv4Addrs { get; set; }

    [JsonPropertyName("ipv6Addrs")]
    public List<string>? Ipv6Addrs { get; set; }

    [JsonPropertyName("ipsIdentifiers")]
    public Dictionary<string, string>? IpsIdentifiers { get; set; }
}
