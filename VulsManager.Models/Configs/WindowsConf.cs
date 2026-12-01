using System.Text.Json.Serialization;

namespace VulsManager.Models.Configs;

public class WindowsConf
{
    [JsonPropertyName("serverSelection")]
    public int? ServerSelection { get; set; }

    [JsonPropertyName("cabPath")]
    public string? CabPath { get; set; }
}
