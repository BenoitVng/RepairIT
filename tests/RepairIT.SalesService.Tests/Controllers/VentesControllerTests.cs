using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.SalesService.Controllers;
using RepairIT.SalesService.Services;
using RepairIT.SalesService.Tests.Outils;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Tests.Controllers;

// Tests du contrôleur des ventes, les services sont simulés avec Moq pour vérifier seulement les codes HTTP
public class VentesControllerTests
{
    private readonly Mock<IVenteService> _venteService = new();
    private readonly Mock<IStatistiqueService> _statistiqueService = new();
    private readonly VentesController _controller;

    public VentesControllerTests()
    {
        _controller = new VentesController(_venteService.Object, _statistiqueService.Object, NullLogger<VentesController>.Instance);
    }

    [Fact]
    public async Task Lister_RetourneOk()
    {
        _venteService.Setup(s => s.ListerAsync()).ReturnsAsync(new List<Vente> { new(), new() });
        var resultat = await _controller.Lister();
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Equal(2, Assert.IsType<List<Vente>>(ok.Value).Count);
    }

    [Fact]
    public async Task TrouverParId_Existante_RetourneOk()
    {
        _venteService.Setup(s => s.TrouverParIdAsync(1)).ReturnsAsync(new Vente { Id = 1 });
        var resultat = await _controller.TrouverParId(1);
        Assert.IsType<OkObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task TrouverParId_Inexistante_RetourneNotFound()
    {
        _venteService.Setup(s => s.TrouverParIdAsync(9)).ReturnsAsync((Vente?)null);
        var resultat = await _controller.TrouverParId(9);
        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Enregistrer_RetourneCreatedAtAction()
    {
        var request = ContexteDeTest.CreerVenteRequest();
        _venteService.Setup(s => s.EnregistrerAsync(request)).ReturnsAsync(new Vente { Id = 7 });
        var resultat = await _controller.Enregistrer(request);
        var cree = Assert.IsType<CreatedAtActionResult>(resultat.Result);
        Assert.Equal(7, cree.RouteValues!["id"]);
    }

    [Fact]
    public async Task ChiffreAffaires_RetourneOk()
    {
        _statistiqueService.Setup(s => s.CalculerChiffreAffairesAsync()).ReturnsAsync(new List<ChiffreAffairesMois> { new() });
        var resultat = await _controller.ChiffreAffaires();
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Single(Assert.IsType<List<ChiffreAffairesMois>>(ok.Value));
    }

    [Fact]
    public async Task TopProduits_RetourneOk()
    {
        _statistiqueService.Setup(s => s.CalculerTopProduitsAsync()).ReturnsAsync(new List<TopProduit> { new() });
        var resultat = await _controller.TopProduits();
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Single(Assert.IsType<List<TopProduit>>(ok.Value));
    }

    [Fact]
    public async Task Statistiques_RetourneOk()
    {
        _statistiqueService.Setup(s => s.CalculerStatistiquesAsync()).ReturnsAsync(new StatistiquesVentes { NombreVentes = 3 });
        var resultat = await _controller.Statistiques();
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Equal(3, Assert.IsType<StatistiquesVentes>(ok.Value).NombreVentes);
    }

    [Fact]
    public async Task ExporterChiffreAffaires_RetourneUnFichierCsv()
    {
        _statistiqueService.Setup(s => s.ExporterChiffreAffairesCsvAsync()).ReturnsAsync("Annee;Mois\n2026;1\n");
        var fichier = Assert.IsType<FileContentResult>(await _controller.ExporterChiffreAffaires());
        Assert.Equal("text/csv", fichier.ContentType);
        Assert.Equal("chiffre-affaires.csv", fichier.FileDownloadName);
    }

    [Fact]
    public async Task ExporterTopProduits_RetourneUnFichierCsv()
    {
        _statistiqueService.Setup(s => s.ExporterTopProduitsCsvAsync()).ReturnsAsync("OrdinateurId\n3\n");
        var fichier = Assert.IsType<FileContentResult>(await _controller.ExporterTopProduits());
        Assert.Equal("text/csv", fichier.ContentType);
        Assert.Equal("top-produits.csv", fichier.FileDownloadName);
    }
}
