using VulsManager.Models.VulnInfos;

namespace VulsManager.Models.CveReport;

public record UnCategorizedCve(
    string Id,
    VulnInfo Vuln
);
