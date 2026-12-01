using System.Text.Json.Serialization;

namespace VulsManager.Models.Github;

public class DependencyGraphManifest
{
    [JsonPropertyName("blobPath")]
    public string BlobPath { get; set; } = string.Empty;

    [JsonPropertyName("filename")]
    public string Filename { get; set; } = string.Empty;

    [JsonPropertyName("repository")]
    public string Repository { get; set; } = string.Empty;

    [JsonPropertyName("dependencies")]
    public List<Dependency> Dependencies { get; set; } = [];
}
