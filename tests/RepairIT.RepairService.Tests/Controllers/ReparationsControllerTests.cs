using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.RepairService.Controllers;
using RepairIT.RepairService.Services;
using RepairIT.RepairService.Tests.Outils;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Tests.Controllers;

// Tests du contrôleur réparation, le service est simulé avec Moq
public class ReparationsControllerTests
{
    private readonly Mock<IReparationService> _service = new();
    private readonly ReparationsController _controller;

    public ReparationsControllerTests()
    {
        _controller = new ReparationsController(_service.Object, NullLogger<ReparationsController>.Instance);
    }

    [Fact]
    public async Task Lister_TransmetLeFiltreArchivees()
    {
        _service.Setup(s => s.ListerAsync(true)).ReturnsAsync(new List<Reparation> { new() });
        var resultat = await _controller.Lister(true);
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Single(Assert.IsType<List<Reparation>>(ok.Value));
    }

    [Fact]
    public async Task TrouverParId_Inexistante_RetourneNotFound()
    {
        _service.Setup(s => s.TrouverParIdAsync(9)).ReturnsAsync((Reparation?)null);
        var resultat = await _controller.TrouverParId(9);
        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task TrouverParId_Existante_RetourneOk()
    {
        _service.Setup(s => s.TrouverParIdAsync(1)).ReturnsAsync(new Reparation { Id = 1 });
        var resultat = await _controller.TrouverParId(1);
        Assert.IsType<OkObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Enregistrer_Succes_RetourneCreatedAtAction()
    {
        var request = ContexteDeTest.CreerReparationRequest(1);
        _service.Setup(s => s.EnregistrerAsync(request)).ReturnsAsync(new Reparation { Id = 4 });
        var resultat = await _controller.Enregistrer(request);
        var cree = Assert.IsType<CreatedAtActionResult>(resultat.Result);
        Assert.Equal(4, cree.RouteValues!["id"]);
    }

    [Fact]
    public async Task Enregistrer_ClientInexistant_RetourneBadRequest()
    {
        _service.Setup(s => s.EnregistrerAsync(It.IsAny<ReparationRequest>())).ReturnsAsync((Reparation?)null);
        var resultat = await _controller.Enregistrer(ContexteDeTest.CreerReparationRequest(999));
        Assert.IsType<BadRequestObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Cloturer_Succes_RetourneOk()
    {
        _service.Setup(s => s.CloturerAsync(1, It.IsAny<ClotureRequest>())).ReturnsAsync(new Reparation { Id = 1 });
        var resultat = await _controller.Cloturer(1, new ClotureRequest { Montant = 50m });
        Assert.IsType<OkObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Cloturer_Inexistante_RetourneNotFound()
    {
        _service.Setup(s => s.CloturerAsync(9, It.IsAny<ClotureRequest>())).ReturnsAsync((Reparation?)null);
        var resultat = await _controller.Cloturer(9, new ClotureRequest { Montant = 50m });
        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Cloturer_DejaCloturee_RetourneBadRequest()
    {
        _service.Setup(s => s.CloturerAsync(1, It.IsAny<ClotureRequest>())).ThrowsAsync(new InvalidOperationException("déjà clôturée"));
        var resultat = await _controller.Cloturer(1, new ClotureRequest { Montant = 50m });
        Assert.IsType<BadRequestObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Archiver_Succes_RetourneOk()
    {
        _service.Setup(s => s.ArchiverAsync(1)).ReturnsAsync(new Reparation { Id = 1, EstArchivee = true });
        var resultat = await _controller.Archiver(1);
        Assert.IsType<OkObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Archiver_Inexistante_RetourneNotFound()
    {
        _service.Setup(s => s.ArchiverAsync(9)).ReturnsAsync((Reparation?)null);
        var resultat = await _controller.Archiver(9);
        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Archiver_NonCloturee_RetourneBadRequest()
    {
        _service.Setup(s => s.ArchiverAsync(1)).ThrowsAsync(new InvalidOperationException("pas clôturée"));
        var resultat = await _controller.Archiver(1);
        Assert.IsType<BadRequestObjectResult>(resultat.Result);
    }
}
