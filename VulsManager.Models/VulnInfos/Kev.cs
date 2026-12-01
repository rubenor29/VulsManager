using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class Kev
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("vendor_project")]
    public string? VendorProject { get; set; }

    [JsonPropertyName("product")]
    public string? Product { get; set; }

    [JsonPropertyName("vulnerability_name")]
    public string? VulnerabilityName { get; set; }

    [JsonPropertyName("short_description")]
    public string? ShortDescription { get; set; }

    [JsonPropertyName("required_action")]
    public string? RequiredAction { get; set; }

    [JsonPropertyName("known_ransomware_campaign_use")]
    public string? KnownRansomwareCampaignUse { get; set; }

    [JsonPropertyName("date_added")]
    public DateTimeOffset? DateAdded { get; set; }

    [JsonPropertyName("due_date")]
    public DateTimeOffset? DueDate { get; set; }

    [JsonPropertyName("cisa")]
    public CisaKev? Cisa { get; set; }

    [JsonPropertyName("vulncheck")]
    public VulnCheckKev? VulnCheck { get; set; }

    [JsonPropertyName("enisa")]
    public EnisaKev? Enisa { get; set; }
}
