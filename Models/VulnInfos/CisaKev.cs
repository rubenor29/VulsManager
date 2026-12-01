using System.Text.Json.Serialization;

namespace VulsManager.Models.VulnInfos;

public class CisaKev
{
    [JsonPropertyName("note")]
    public string? Note { get; set; }
}
