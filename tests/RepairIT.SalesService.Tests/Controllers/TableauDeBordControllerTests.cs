using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using RepairIT.SalesService.Controllers;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Tests.Controllers;

// Test du contrôleur du tableau de bord, le service est simulé avec Moq
public class TableauDeBordControllerTests
{
    [Fact]
    public async Task Obtenir_RetourneOkAvecLeTableauDeBord()
    {
        var service = new Mock<IStatistiqueService>();
        var tableau = new TableauDeBord();
        service.Setup(s => s.ObtenirTableauDeBordAsync()).ReturnsAsync(tableau);
        var controller = new TableauDeBordController(service.Object, NullLogger<TableauDeBordController>.Instance);
        var resultat = await controller.Obtenir();
        var ok = Assert.IsType<OkObjectResult>(resultat.Result);
        Assert.Same(tableau, ok.Value);
    }
}
