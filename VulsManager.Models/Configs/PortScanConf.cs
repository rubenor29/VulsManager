using System.Text.Json.Serialization;

namespace VulsManager.Models.Configs;

public class PortScanConf
{
    [JsonPropertyName("scannerBinPath")]
    public string? ScannerBinPath { get; set; }

    [JsonPropertyName("hasPrivileged")]
    public bool? HasPrivileged { get; set; }

    [JsonPropertyName("scanTechniques")]
    public List<string>? ScanTechniques { get; set; }

    [JsonPropertyName("sourcePort")]
    public string? SourcePort { get; set; }
}
