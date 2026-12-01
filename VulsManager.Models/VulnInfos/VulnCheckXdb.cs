using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class VulnCheckXdb
{
    [JsonPropertyName("xdb_id")]
    public string? XdbId { get; set; }

    [JsonPropertyName("xdb_url")]
    public string? XdbUrl { get; set; }

    [JsonPropertyName("date_added")]
    public DateTimeOffset? DateAdded { get; set; }

    [JsonPropertyName("exploit_type")]
    public string? ExploitType { get; set; }

    [JsonPropertyName("clone_ssh_url")]
    public string? CloneSshUrl { get; set; }
}
