using System.Text.Json;
using System.Text.Json.Serialization;
using VulsManager.Models.ScanResults;

namespace VulsManager.Serialization;

[JsonSerializable(typeof(ScanResultDTO))]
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
public partial class AppJsonContext : JsonSerializerContext { }
