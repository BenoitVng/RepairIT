using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Services;

// Interface utilisée par les contrôleurs, simulée avec Moq dans les tests
public interface IStatistiqueService
{
    Task<List<ChiffreAffairesMois>> CalculerChiffreAffairesAsync();
    Task<List<TopProduit>> CalculerTopProduitsAsync();
    Task<StatistiquesVentes> CalculerStatistiquesAsync();
    Task<TableauDeBord> ObtenirTableauDeBordAsync();
    Task<string> ExporterChiffreAffairesCsvAsync();
    Task<string> ExporterTopProduitsCsvAsync();
}
