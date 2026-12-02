namespace VulsManager.Models.CveReport;

public record SortedCves(
    List<CategorizedCve> CategorizedCves,
    List<UnCategorizedCve> UnCategorizedCves
);
