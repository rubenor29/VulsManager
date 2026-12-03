using System.Text.Json.Serialization;

namespace VulsManager.Models.CveReport;

public class SortedCves(
    List<CategorizedCve> categorizedCves,
    List<UnCategorizedCve> unCategorizedCves
)
{
    [JsonPropertyName("categorizedCve")]
    public List<CategorizedCve> CategorizedCves { get; set; } = categorizedCves;

    [JsonPropertyName("uncategorizedCve")]
    public List<UnCategorizedCve> UnCategorizedCves { get; set; } = unCategorizedCves;
}
