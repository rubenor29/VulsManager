using System.Text.Json.Serialization;
using VulsManager.Models.Cwes;

namespace VulsManager.Models.ScanResults;


public class CweDictEntry
{
    [JsonPropertyName("en")]
    public Cwe? En { get; set; }

    [JsonPropertyName("ja")]
    public Cwe? Ja { get; set; }

    [JsonPropertyName("owaspTopTens")]
    public Dictionary<string, string> OwaspTopTens { get; set; } = [];

    [JsonPropertyName("cweTopTwentyfives")]
    public Dictionary<string, string> CweTopTwentyfives { get; set; } = [];

    [JsonPropertyName("sansTopTwentyfives")]
    public Dictionary<string, string> SansTopTwentyfives { get; set; } = [];
}
