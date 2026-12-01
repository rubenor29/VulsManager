using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class EnisaKev
{
    [JsonPropertyName("date_reported")]
    public DateTimeOffset? DateReported { get; set; }

    [JsonPropertyName("patched_since")]
    public string? PatchedSince { get; set; }

    [JsonPropertyName("origin_source")]
    public string? OriginSource { get; set; }

    [JsonPropertyName("exploitation_type")]
    public string? ExploitationType { get; set; }

    [JsonPropertyName("threat_actors_exploiting")]
    public string? ThreatActorsExploiting { get; set; }
}
