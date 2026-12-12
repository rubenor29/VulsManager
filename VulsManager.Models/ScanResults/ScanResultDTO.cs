using System.Text.Json.Serialization;
using VulsManager.Models.CveReport;

namespace VulsManager.Models.ScanResults;

public record ScanResultDTO : ScanResult
{
    [JsonPropertyName("sortedCves")]
    public SortedCves SortedCves { get; set; } = null!;

    public ScanResultDTO(ScanResult src, SortedCves sortedCves)
    {
        JsonVersion = src.JsonVersion;
        Lang = src.Lang;
        ServerUuid = src.ServerUuid;
        ServerName = src.ServerName;
        Family = src.Family;
        Release = src.Release;
        Container = src.Container;
        Platform = src.Platform;
        Ipv4Addrs = src.Ipv4Addrs;
        Ipv6Addrs = src.Ipv6Addrs;
        IpsIdentifiers = src.IpsIdentifiers;
        ScannedAt = src.ScannedAt;
        ScanMode = src.ScanMode;
        ScannedVersion = src.ScannedVersion;
        ScannedRevision = src.ScannedRevision;
        ScannedBy = src.ScannedBy;
        ScannedVia = src.ScannedVia;
        ScannedIpv4Addrs = src.ScannedIpv4Addrs;
        ScannedIpv6Addrs = src.ScannedIpv6Addrs;
        ReportedAt = src.ReportedAt;
        ReportedVersion = src.ReportedVersion;
        ReportedRevision = src.ReportedRevision;
        ReportedBy = src.ReportedBy;
        Errors = src.Errors;
        Warnings = src.Warnings;
        ScannedCves = src.ScannedCves;
        RunningKernel = src.RunningKernel;
        Packages = src.Packages;
        SrcPackages = src.SrcPackages;
        EnabledDnfModules = src.EnabledDnfModules;
        WordPressPackages = src.WordPressPackages;
        GitHubManifests = src.GitHubManifests;
        LibraryScanners = src.LibraryScanners;
        WindowsKB = src.WindowsKB;
        CweDict = src.CweDict;
        CapecDict = src.CapecDict;
        AttackDict = src.AttackDict;
        Optional = src.Optional;
        Config = src.Config;
        SortedCves = sortedCves;
    }
}
