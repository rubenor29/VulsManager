using System.Text.Json;
using System.Text.Json.Serialization;
using VulsManager.Models.LogUtil;

namespace VulsManager.Models.Configs;

public class Config : LogOpts
{
    [JsonPropertyName("httpProxy")]
    public string? HttpProxy { get; set; }

    [JsonPropertyName("resultsDir")]
    public string? ResultsDir { get; set; }

    [JsonPropertyName("pipe")]
    public bool? Pipe { get; set; }

    [JsonPropertyName("default")]
    public ServerInfo Default { get; set; } = null!;

    [JsonPropertyName("servers")]
    public Dictionary<string, ServerInfo>? Servers { get; set; }

    [JsonPropertyName("vuls2")]
    public Vuls2Conf Vuls2 { get; set; } = null!;

    // logLevel, si lo querés mapear, va SOLO acá (LogOpts no lo tiene en Go)
    [JsonPropertyName("logLevel")]
    public string? LogLevel { get; set; }

    [JsonExtensionData]
    public Dictionary<string, JsonElement>? Extra { get; set; }
}
