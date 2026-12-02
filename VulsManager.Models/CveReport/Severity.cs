using System.Text.Json.Serialization;

namespace VulsManager.Models.CveReport;

public enum Severity
{
    [JsonStringEnumMemberName("CRITICAL")]
    Critical,
    [JsonStringEnumMemberName("HIGH")]
    High,
    [JsonStringEnumMemberName("MEDIUM")]
    Medium,
    [JsonStringEnumMemberName("LOW")]
    Low,
    [JsonStringEnumMemberName("NONE")]
    None
}