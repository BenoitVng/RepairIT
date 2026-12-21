using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RepairIT.SalesService.Configuration;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Tests.Outils;

namespace RepairIT.SalesService.Tests.Data;

// Tests de l'initialisation de la base au démarrage
public class SalesDbInitializerTests
{
    private static SalesDbInitializer CreerInitialiseur(SalesDbContext contexte, bool seed)
    {
        var options = Options.Create(new DatabaseOptions { SeedOnStartup = seed });
        return new SalesDbInitializer(contexte, options, NullLogger<SalesDbInitializer>.Instance);
    }

    [Fact]
    public void Initialiser_BaseVide_AjouteLesVentes()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        CreerInitialiseur(contexte, true).Initialiser();
        Assert.Equal(6, contexte.Ventes.Count());
    }

    [Fact]
    public void Initialiser_AppeleDeuxFois_NeDupliquePasLesDonnees()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var initialiseur = CreerInitialiseur(contexte, true);
        initialiseur.Initialiser();
        initialiseur.Initialiser();
        Assert.Equal(6, contexte.Ventes.Count());
    }

    [Fact]
    public void Initialiser_SeedDesactive_LaisseLaBaseVide()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        CreerInitialiseur(contexte, false).Initialiser();
        Assert.Empty(contexte.Ventes);
    }
}
