// Codigo vibecodeado

using VulsManager.Models.CveContents;
using VulsManager.Models.CveReport;
using VulsManager.Models.VulnInfos;

namespace VulsManager.Services;

public class CveOrganizer
{
    private static readonly CvssVersion[] PreferredCvssVersions =
    [
        CvssVersion.Cvss40,
        CvssVersion.Cvss3,
        CvssVersion.Cvss2,
    ];

    /// <summary>
    /// Clasifica las vulnerabilidades con métricas CVSS o avisos de distribución,
    /// y devuelve ambas listas en un orden determinista.
    /// </summary>
    public static SortedCves SortVulnsBySeverity(Dictionary<string, VulnInfo> vulns)
    {
        List<CategorizedCve> categorizedCves = [];
        List<UnCategorizedCve> uncategorizedCves = [];

        foreach (var (key, vulnerability) in vulns)
        {
            var cveId = vulnerability.CveId ?? key;
            var threat = FindThreat(vulnerability);

            if (threat is null)
                uncategorizedCves.Add(new(cveId, vulnerability));
            else
                categorizedCves.Add(
                    new(
                        cveId,
                        vulnerability,
                        threat.Severity,
                        threat.Score,
                        threat.Source,
                        threat.CvssVersion,
                        threat.Description
                    )
                );
        }

        categorizedCves.Sort(CompareCategorizedCves);
        uncategorizedCves.Sort(
            (left, right) => string.Compare(left.Id, right.Id, StringComparison.Ordinal)
        );

        return new(categorizedCves, uncategorizedCves);
    }

    private static int CompareCategorizedCves(CategorizedCve left, CategorizedCve right)
    {
        var comparison = GetSeverityRank(right.Severity).CompareTo(GetSeverityRank(left.Severity));
        if (comparison != 0)
            return comparison;

        comparison = (right.Score ?? -1).CompareTo(left.Score ?? -1);
        return comparison != 0
            ? comparison
            : string.Compare(left.Id, right.Id, StringComparison.Ordinal);
    }

    private static Threat? FindThreat(VulnInfo vulnerability)
    {
        var sourcedContents = GetSourcedContents(vulnerability);

        // Prioriza la versión CVSS más reciente antes de recurrir a avisos de distribución.
        foreach (var version in PreferredCvssVersions)
        {
            var bestThreat = sourcedContents
                .Select(content => CreateCvssThreat(content, version))
                .OfType<Threat>()
                .OrderByDescending(threat => GetSeverityRank(threat.Severity))
                .ThenByDescending(threat => threat.Score ?? -1)
                .ThenBy(threat => threat.Source, StringComparer.Ordinal)
                .FirstOrDefault();

            if (bestThreat is not null)
                return bestThreat;
        }

        return FindBestDistroThreat(vulnerability.DistroAdvisories);
    }

    private static List<SourcedCveContent> GetSourcedContents(VulnInfo vulnerability)
    {
        List<SourcedCveContent> sourcedContents = [];

        if (vulnerability.CveContents is null)
            return sourcedContents;

        foreach (var (source, contents) in vulnerability.CveContents)
        {
            if (contents is null)
                continue;

            sourcedContents.AddRange(
                contents.Select(content => new SourcedCveContent(source, content))
            );
        }

        return sourcedContents;
    }

    private static Threat? CreateCvssThreat(SourcedCveContent sourcedContent, CvssVersion version)
    {
        var metric = GetCvssMetric(sourcedContent.Content, version);
        return metric is null
            ? null
            : new Threat(
                metric.Score,
                metric.Severity,
                sourcedContent.Source,
                version,
                sourcedContent.Content.Summary
            );
    }

    private static Threat? FindBestDistroThreat(List<DistroAdvisory>? advisories) =>
        (advisories ?? [])
            .Select(advisory =>
            {
                var severity = ParseSeverity(advisory.Severity);
                return severity is null
                    ? null
                    : new Threat(
                        null,
                        severity.Value,
                        advisory.AdvisoryId,
                        CvssVersion.Distro,
                        advisory.Description
                    );
            })
            .OfType<Threat>()
            .OrderByDescending(threat => GetSeverityRank(threat.Severity))
            .ThenBy(threat => threat.Source, StringComparer.Ordinal)
            .FirstOrDefault();

    private static CvssMetric? GetCvssMetric(CveContent content, CvssVersion version)
    {
        var (score, rawSeverity) = version switch
        {
            CvssVersion.Cvss40 => (content.Cvss40Score, content.Cvss40Severity),
            CvssVersion.Cvss3 => (content.Cvss3Score, content.Cvss3Severity),
            CvssVersion.Cvss2 => (content.Cvss2Score, content.Cvss2Severity),
            _ => (-1, null),
        };

        if (double.IsFinite(score) && score is > 0 and <= 10)
            return new CvssMetric(score, GetSeverityFromScore(score));

        var severity = ParseSeverity(rawSeverity);
        if (severity is null)
            return null;

        return new CvssMetric(severity == Severity.None ? 0 : null, severity.Value);
    }

    private static Severity GetSeverityFromScore(double score) =>
        score switch
        {
            >= 9 => Severity.Critical,
            >= 7 => Severity.High,
            >= 4 => Severity.Medium,
            > 0 => Severity.Low,
            _ => Severity.None,
        };

    private static Severity? ParseSeverity(string? value) =>
        value?.Trim().ToUpperInvariant() switch
        {
            "CRITICAL" => Severity.Critical,
            "HIGH" or "IMPORTANT" => Severity.High,
            "MEDIUM" or "MODERATE" => Severity.Medium,
            "LOW" or "NEGLIGIBLE" => Severity.Low,
            "NONE" => Severity.None,
            _ => null,
        };

    private static int GetSeverityRank(Severity severity) =>
        severity switch
        {
            Severity.Critical => 5,
            Severity.High => 4,
            Severity.Medium => 3,
            Severity.Low => 2,
            Severity.None => 1,
            _ => 0,
        };

    private sealed record SourcedCveContent(string Source, CveContent Content);

    private sealed record Threat(
        double? Score,
        Severity Severity,
        string Source,
        CvssVersion CvssVersion,
        string? Description
    );
}
