using Microsoft.AspNetCore.Mvc;
using RepairIT.CatalogService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.CatalogService.Controllers;

[ApiController]
[Route("api/ordinateurs")]
// Routes du CRUD des ordinateurs, la logique est dans OrdinateurService
public class OrdinateursController : ControllerBase
{
    private readonly IOrdinateurService _service;
    private readonly ILogger<OrdinateursController> _logger;

    public OrdinateursController(IOrdinateurService service, ILogger<OrdinateursController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // Renvoie tout le catalogue
    [HttpGet]
    public async Task<ActionResult<List<Ordinateur>>> Lister()
    {
        _logger.LogInformation("Liste des ordinateurs demandée");
        return Ok(await _service.ListerAsync());
    }

    // Renvoie un ordinateur, ou 404 s'il n'existe pas
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Ordinateur>> TrouverParId(int id)
    {
        var ordinateur = await _service.TrouverParIdAsync(id);
        if (ordinateur == null)
        {
            return NotFound($"Aucun ordinateur avec l'identifiant {id}.");
        }
        return Ok(ordinateur);
    }

    // Ajoute un ordinateur, la validation du DTO renvoie 400 si un champ est faux
    [HttpPost]
    public async Task<ActionResult<Ordinateur>> Ajouter([FromBody] OrdinateurRequest request)
    {
        var ordinateur = await _service.AjouterAsync(request);
        return CreatedAtAction(nameof(TrouverParId), new { id = ordinateur.Id }, ordinateur);
    }

    // Modifie un ordinateur existant
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Ordinateur>> Modifier(int id, [FromBody] OrdinateurRequest request)
    {
        var ordinateur = await _service.ModifierAsync(id, request);
        if (ordinateur == null)
        {
            return NotFound($"Aucun ordinateur avec l'identifiant {id}.");
        }
        return Ok(ordinateur);
    }

    // Supprime un ordinateur, 204 si tout s'est bien passé
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Supprimer(int id)
    {
        var supprime = await _service.SupprimerAsync(id);
        if (!supprime)
        {
            return NotFound($"Aucun ordinateur avec l'identifiant {id}.");
        }
        return NoContent();
    }
}
