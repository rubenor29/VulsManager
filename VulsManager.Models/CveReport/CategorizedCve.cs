using VulsManager.Models.VulnInfos;

namespace VulsManager.Models.CveReport;

public record CategorizedCve(
    string Id,
    VulnInfo Vuln,
    Severity Severity,
    double? Score,
    string Source,
    CvssVersion CvssVersion
);

