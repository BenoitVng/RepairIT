using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Data;

// Ventes de démonstration insérées au premier démarrage
public static class SalesSeedData
{
    // Les identifiants et les prix correspondent aux données de démo des autres services
    public static List<Vente> Ventes()
    {
        var maintenant = DateTime.UtcNow;
        return new List<Vente>
        {
            Creer(1, 2, 1, 1299.00m, maintenant.AddMonths(-2)),
            Creer(2, 3, 3, 489.00m, maintenant.AddMonths(-2)),
            Creer(3, 2, 3, 489.00m, maintenant.AddMonths(-1)),
            Creer(4, 4, 4, 1199.00m, maintenant.AddMonths(-1)),
            Creer(1, 3, 3, 489.00m, maintenant.AddDays(-1)),
            Creer(2, 2, 1, 1299.00m, maintenant)
        };
    }

    private static Vente Creer(int clientId, int utilisateurId, int ordinateurId, decimal montant, DateTime dateVente)
    {
        return new Vente
        {
            ClientId = clientId,
            UtilisateurId = utilisateurId,
            OrdinateurId = ordinateurId,
            Montant = montant,
            DateVente = dateVente
        };
    }
}
