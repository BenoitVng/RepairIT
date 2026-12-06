using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RepairIT.RepairService.Configuration;
using RepairIT.RepairService.Data;
using RepairIT.RepairService.Tests.Outils;

namespace RepairIT.RepairService.Tests.Data;

// Tests de l'initialisation de la base au démarrage
public class RepairDbInitializerTests
{
    private static RepairDbInitializer CreerInitialiseur(RepairDbContext contexte, bool seed)
    {
        var options = Options.Create(new DatabaseOptions { SeedOnStartup = seed });
        return new RepairDbInitializer(contexte, options, NullLogger<RepairDbInitializer>.Instance);
    }

    [Fact]
    public void Initialiser_BaseVide_AjouteClientsEtReparations()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        CreerInitialiseur(contexte, true).Initialiser();
        Assert.Equal(4, contexte.Clients.Count());
        Assert.Equal(3, contexte.Reparations.Count());
    }

    [Fact]
    public void Initialiser_AppeleDeuxFois_NeDupliquePasLesDonnees()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var initialiseur = CreerInitialiseur(contexte, true);
        initialiseur.Initialiser();
        initialiseur.Initialiser();
        Assert.Equal(4, contexte.Clients.Count());
        Assert.Equal(3, contexte.Reparations.Count());
    }

    [Fact]
    public void Initialiser_SeedDesactive_LaisseLaBaseVide()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        CreerInitialiseur(contexte, false).Initialiser();
        Assert.Empty(contexte.Clients);
        Assert.Empty(contexte.Reparations);
    }
}
