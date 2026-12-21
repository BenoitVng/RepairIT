using Microsoft.Extensions.Logging.Abstractions;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;
using RepairIT.SalesService.Tests.Outils;

namespace RepairIT.SalesService.Tests.Services;

// Tests du service des ventes avec une base EF Core en mémoire
public class VenteServiceTests
{
    private static VenteService CreerService(SalesDbContext contexte)
    {
        return new VenteService(contexte, NullLogger<VenteService>.Instance);
    }

    [Fact]
    public async Task EnregistrerAsync_CreeLaVenteAvecLaDateDuJour()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var avant = DateTime.UtcNow;
        var vente = await CreerService(contexte).EnregistrerAsync(ContexteDeTest.CreerVenteRequest());
        Assert.True(vente.Id > 0);
        Assert.Equal(489.90m, vente.Montant);
        Assert.Equal(1, vente.ClientId);
        Assert.Equal(2, vente.UtilisateurId);
        Assert.Equal(3, vente.OrdinateurId);
        Assert.InRange(vente.DateVente, avant, DateTime.UtcNow);
        Assert.Single(contexte.Ventes);
    }

    [Fact]
    public async Task ListerAsync_RetourneLesVentesLesPlusRecentesEnPremier()
    {
        using var contexte = ContexteDeTest.CreerContexteAvecVentes();
        var ventes = await CreerService(contexte).ListerAsync();
        Assert.Equal(4, ventes.Count);
        Assert.Equal(3, ventes.First().OrdinateurId);
        Assert.Equal(2025, ventes.Last().DateVente.Year);
    }

    [Fact]
    public async Task TrouverParIdAsync_RetourneLaVenteOuNull()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var service = CreerService(contexte);
        var vente = await service.EnregistrerAsync(ContexteDeTest.CreerVenteRequest());
        Assert.NotNull(await service.TrouverParIdAsync(vente.Id));
        Assert.Null(await service.TrouverParIdAsync(999));
    }
}
