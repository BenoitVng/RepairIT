using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;

namespace RepairIT.SalesService.Controllers;

// Données du tableau de bord commercial, qui seront affichées par le front
[ApiController]
[Route("api/tableau-de-bord")]
public class TableauDeBordController : ControllerBase
{
    private readonly IStatistiqueService _service;
    private readonly ILogger<TableauDeBordController> _logger;

    public TableauDeBordController(IStatistiqueService service, ILogger<TableauDeBordController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // Statistiques, chiffre d'affaires, top produits et dernières ventes en un seul appel
    [HttpGet]
    public async Task<ActionResult<TableauDeBord>> Obtenir()
    {
        _logger.LogInformation("Tableau de bord demandé");
        return Ok(await _service.ObtenirTableauDeBordAsync());
    }
}
