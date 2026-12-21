using RepairIT.Shared.Models;

namespace RepairIT.Shared.Dtos;

// Toutes les données du tableau de bord commercial en une seule réponse
public class TableauDeBord
{
    public StatistiquesVentes Statistiques { get; set; } = new();
    public List<ChiffreAffairesMois> ChiffreAffaires { get; set; } = new();
    public List<TopProduit> TopProduits { get; set; } = new();
    public List<Vente> DernieresVentes { get; set; } = new();
}
