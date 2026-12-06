using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.RepairService.Controllers;
using RepairIT.RepairService.Services;
using RepairIT.RepairService.Tests.Outils;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Tests.Controllers;

// Tests du contrôleur client, le service est simulé avec Moq pour vérifier seulement les codes HTTP
public class ClientsControllerTests
{
    private readonly Mock<IClientService> _service = new();
    private readonly ClientsController _controller;

    public ClientsControllerTests()
    {
        _controller = new ClientsController(_service.Object, NullLogger<ClientsController>.Instance);
    }

    [Fact]
    public async Task Lister_RetourneOk()
    {
        _service.Setup(s => s.ListerAsync()).ReturnsAsync(new List<Client> { new(), new() });
        var resultat = await _controller.Lister();
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Equal(2, Assert.IsType<List<Client>>(ok.Value).Count);
    }

    [Fact]
    public async Task TrouverParId_Inexistant_RetourneNotFound()
    {
        _service.Setup(s => s.TrouverParIdAsync(9)).ReturnsAsync((Client?)null);
        var resultat = await _controller.TrouverParId(9);
        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task TrouverParId_Existant_RetourneOk()
    {
        _service.Setup(s => s.TrouverParIdAsync(1)).ReturnsAsync(new Client { Id = 1 });
        var resultat = await _controller.TrouverParId(1);
        Assert.IsType<OkObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Ajouter_RetourneCreatedAtAction()
    {
        var request = ContexteDeTest.CreerClientRequest();
        _service.Setup(s => s.AjouterAsync(request)).ReturnsAsync(new Client { Id = 7 });
        var resultat = await _controller.Ajouter(request);
        var cree = Assert.IsType<CreatedAtActionResult>(resultat.Result);
        Assert.Equal(7, cree.RouteValues!["id"]);
    }

    [Fact]
    public async Task Modifier_Existant_RetourneOk()
    {
        var request = ContexteDeTest.CreerClientRequest();
        _service.Setup(s => s.ModifierAsync(3, request)).ReturnsAsync(new Client { Id = 3 });
        var resultat = await _controller.Modifier(3, request);
        Assert.IsType<OkObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Modifier_Inexistant_RetourneNotFound()
    {
        _service.Setup(s => s.ModifierAsync(It.IsAny<int>(), It.IsAny<ClientRequest>())).ReturnsAsync((Client?)null);
        var resultat = await _controller.Modifier(3, ContexteDeTest.CreerClientRequest());
        Assert.IsType<NotFoundObjectResult>(resultat.Result);
    }

    [Fact]
    public async Task Exporter_RetourneUnFichierCsv()
    {
        _service.Setup(s => s.ExporterCsvAsync()).ReturnsAsync("Id;Nom\n1;Durand\n");
        var resultat = await _controller.Exporter();
        var fichier = Assert.IsType<FileContentResult>(resultat);
        Assert.Equal("text/csv", fichier.ContentType);
        Assert.Equal("clients.csv", fichier.FileDownloadName);
    }
}
