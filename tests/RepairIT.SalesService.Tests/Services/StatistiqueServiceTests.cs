using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using RepairIT.SalesService.Configuration;
using RepairIT.SalesService.Data;
using RepairIT.SalesService.Services;
using RepairIT.SalesService.Tests.Outils;

namespace RepairIT.SalesService.Tests.Services;

// Tests des calculs du tableau de bord avec une base EF Core en mémoire
public class StatistiqueServiceTests
{
    private static StatistiqueService CreerService(SalesDbContext contexte, int nombreTop = 5, int nombreVentes = 10)
    {
        var options = Options.Create(new TableauDeBordOptions { NombreTopProduits = nombreTop, NombreDernieresVentes = nombreVentes });
        return new StatistiqueService(contexte, options, NullLogger<StatistiqueService>.Instance);
    }

    private static string[] LireLignes(string csv)
    {
        return csv.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);
    }

    [Fact]
    public async Task CalculerChiffreAffairesAsync_RegroupeLesVentesParMois()
    {
        using var contexte = ContexteDeTest.CreerContexteAvecVentes();
        var mois = await CreerService(contexte).CalculerChiffreAffairesAsync();
        Assert.Equal(3, mois.Count);
        Assert.Equal(2025, mois[0].Annee);
        Assert.Equal(12, mois[0].Mois);
        Assert.Equal(1300m, mois[1].Montant);
        Assert.Equal(2, mois[1].NombreVentes);
        Assert.Equal(2, mois[2].Mois);
    }

    [Fact]
    public async Task CalculerTopProduitsAsync_ClasseParNombreDeVentesPuisParMontant()
    {
        using var contexte = ContexteDeTest.CreerContexteAvecVentes();
        var produits = await CreerService(contexte).CalculerTopProduitsAsync();
        Assert.Equal(new[] { 2, 1, 3 }, produits.Select(p => p.OrdinateurId));
        Assert.Equal(2, produits[0].NombreVentes);
        Assert.Equal(600m, produits[0].Montant);
    }

    [Fact]
    public async Task CalculerTopProduitsAsync_RespecteLeNombreConfigure()
    {
        using var contexte = ContexteDeTest.CreerContexteAvecVentes();
        var produits = await CreerService(contexte, nombreTop: 1).CalculerTopProduitsAsync();
        Assert.Single(produits);
    }

    [Fact]
    public async Task CalculerStatistiquesAsync_CalculeLesTotaux()
    {
        using var contexte = ContexteDeTest.CreerContexteAvecVentes();
        var statistiques = await CreerService(contexte).CalculerStatistiquesAsync();
        Assert.Equal(4, statistiques.NombreVentes);
        Assert.Equal(2000m, statistiques.ChiffreAffaires);
        Assert.Equal(500m, statistiques.MontantMoyen);
        Assert.Equal(300m, statistiques.MontantMin);
        Assert.Equal(1000m, statistiques.MontantMax);
    }

    [Fact]
    public async Task CalculerStatistiquesAsync_SansVente_RetourneDesZeros()
    {
        using var contexte = ContexteDeTest.CreerContexte();
        var statistiques = await CreerService(contexte).CalculerStatistiquesAsync();
        Assert.Equal(0, statistiques.NombreVentes);
        Assert.Equal(0m, statistiques.MontantMoyen);
    }

    [Fact]
    public async Task ObtenirTableauDeBordAsync_RassembleToutesLesDonnees()
    {
        using var contexte = ContexteDeTest.CreerContexteAvecVentes();
        var tableau = await CreerService(contexte, nombreVentes: 2).ObtenirTableauDeBordAsync();
        Assert.Equal(4, tableau.Statistiques.NombreVentes);
        Assert.Equal(3, tableau.ChiffreAffaires.Count);
        Assert.Equal(3, tableau.TopProduits.Count);
        Assert.Equal(2, tableau.DernieresVentes.Count);
        Assert.Equal(400m, tableau.DernieresVentes.First().Montant);
    }

    [Fact]
    public async Task ExporterChiffreAffairesCsvAsync_ContientUneLigneParMois()
    {
        using var contexte = ContexteDeTest.CreerContexteAvecVentes();
        var lignes = LireLignes(await CreerService(contexte).ExporterChiffreAffairesCsvAsync());
        Assert.Equal(4, lignes.Length);
        Assert.Equal("Annee;Mois;NombreVentes;Montant", lignes[0]);
        Assert.Equal("2026;1;2;1300,00", lignes[2]);
    }

    [Fact]
    public async Task ExporterTopProduitsCsvAsync_ContientUneLigneParProduit()
    {
        using var contexte = ContexteDeTest.CreerContexteAvecVentes();
        var lignes = LireLignes(await CreerService(contexte).ExporterTopProduitsCsvAsync());
        Assert.Equal(4, lignes.Length);
        Assert.Equal("OrdinateurId;NombreVentes;Montant", lignes[0]);
        Assert.Equal("2;2;600,00", lignes[1]);
    }
}
