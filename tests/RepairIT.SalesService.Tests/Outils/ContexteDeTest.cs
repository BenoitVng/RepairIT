using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Tests.Outils;

// Méthodes communes aux tests : base en mémoire et ventes prêtes à l'emploi
public static class ContexteDeTest
{
    // Chaque test a sa propre base en mémoire grâce au nom unique
    public static SalesDbContext CreerContexte()
    {
        var options = new DbContextOptionsBuilder<SalesDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return new SalesDbContext(options);
    }

    // Quatre ventes à des dates fixes, pour que les résultats attendus ne changent jamais
    public static SalesDbContext CreerContexteAvecVentes()
    {
        var contexte = CreerContexte();
        contexte.Ventes.AddRange(
            CreerVente(1, 1000m, new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc)),
            CreerVente(2, 300m, new DateTime(2025, 12, 5, 0, 0, 0, DateTimeKind.Utc)),
            CreerVente(2, 300m, new DateTime(2026, 1, 20, 0, 0, 0, DateTimeKind.Utc)),
            CreerVente(3, 400m, new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc)));
        contexte.SaveChanges();
        return contexte;
    }

    public static VenteRequest CreerVenteRequest()
    {
        return new VenteRequest { Montant = 489.90m, ClientId = 1, UtilisateurId = 2, OrdinateurId = 3 };
    }

    private static Vente CreerVente(int ordinateurId, decimal montant, DateTime dateVente)
    {
        return new Vente { ClientId = 1, UtilisateurId = 2, OrdinateurId = ordinateurId, Montant = montant, DateVente = dateVente };
    }
}
