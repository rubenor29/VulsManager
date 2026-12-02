using System.Text.Json.Serialization;

namespace VulsManager.Models.CveReport;

public enum CvssVersion
{
    [JsonStringEnumMemberName("4.0")]
    Cvss40,
    [JsonStringEnumMemberName("3")]
    Cvss3,
    [JsonStringEnumMemberName("2")]
    Cvss2,
    [JsonStringEnumMemberName("distro")]
    Distro
}
