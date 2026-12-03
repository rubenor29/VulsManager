using Ryn.Ipc;
using VulsManager.Models.ScanResults;
using VulsManager.Serialization;
using VulsManager.Services;

namespace VulsManager.WebViewUI.Commands;

[RynJsonContext(typeof(AppJsonContext))]
public static class ReportCommands
{
    [RynCommand("report.parseScan")]
    public static ScanResultDTO? ParseScan(string filePath)
    {
#pragma warning disable CS0168 // Variable is declared but never used
        try
        {
            var json = File.ReadAllText(filePath);
            if (json is null)
                return null;

            var result = ScanResultSerializer.Deserialize(json);
            var sortedCves = CveOrganizer.SortVulnsBySeverity(result.ScannedCves);
            return new ScanResultDTO(result, sortedCves);
        }
        catch (InvalidOperationException _)
        {
            return null;
        }
#pragma warning restore CS0168 // Variable is declared but never used
    }
}
