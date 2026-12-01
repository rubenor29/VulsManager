using System.Text.Json;
using System.Text.Json.Serialization;
using VulsManager.Models.ScanResults;

[JsonSerializable(typeof(ScanResult))]
[JsonSerializable(typeof(List<ScanResult>))]
[JsonSourceGenerationOptions(
    UseStringEnumConverter = true,
    PropertyNameCaseInsensitive = false,
    AllowTrailingCommas = true,
    ReadCommentHandling = JsonCommentHandling.Skip,
    NumberHandling = JsonNumberHandling.AllowReadingFromString,
    UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
    WriteIndented = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
)]
internal partial class AppJsonContext : JsonSerializerContext { }
