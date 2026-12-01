using System.Text.Json.Serialization;

namespace VulsManager.Models.Configs;

public class WordPressConf
{
    [JsonPropertyName("osUser")]
    public string? OsUser { get; set; }

    [JsonPropertyName("docRoot")]
    public string? DocRoot { get; set; }

    [JsonPropertyName("cmdPath")]
    public string? CmdPath { get; set; }

    [JsonPropertyName("noSudo")]
    public bool? NoSudo { get; set; }
}
