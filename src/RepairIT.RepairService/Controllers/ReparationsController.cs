using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Controllers;

// Routes de la gestion des réparations, la logique est dans ReparationService
[ApiController]
[Route("api/reparations")]
public class ReparationsController : ControllerBase
{
    private readonly IReparationService _service;
    private readonly ILogger<ReparationsController> _logger;

    public ReparationsController(IReparationService service, ILogger<ReparationsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // Réparations en cours par défaut, ou archives avec ?archivees=true
    [HttpGet]
    public async Task<ActionResult<List<Reparation>>> Lister([FromQuery] bool archivees = false)
    {
        _logger.LogInformation("Liste des réparations demandée (archivées : {Archivees})", archivees);
        return Ok(await _service.ListerAsync(archivees));
    }

    // Renvoie une réparation, ou 404 si elle n'existe pas
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Reparation>> TrouverParId(int id)
    {
        var reparation = await _service.TrouverParIdAsync(id);
        if (reparation == null)
        {
            return NotFound($"Aucune réparation avec l'identifiant {id}.");
        }
        return Ok(reparation);
    }

    // Enregistre une réparation, 400 si le client n'existe pas
    [HttpPost]
    public async Task<ActionResult<Reparation>> Enregistrer([FromBody] ReparationRequest request)
    {
        var reparation = await _service.EnregistrerAsync(request);
        if (reparation == null)
        {
            return BadRequest($"Aucun client avec l'identifiant {request.ClientId}.");
        }
        return CreatedAtAction(nameof(TrouverParId), new { id = reparation.Id }, reparation);
    }

    // Clôture une réparation avec le montant facturé
    [HttpPut("{id:int}/cloturer")]
    public async Task<ActionResult<Reparation>> Cloturer(int id, [FromBody] ClotureRequest request)
    {
        try
        {
            var reparation = await _service.CloturerAsync(id, request);
            if (reparation == null)
            {
                return NotFound($"Aucune réparation avec l'identifiant {id}.");
            }
            return Ok(reparation);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    // Archive une réparation déjà clôturée
    [HttpPut("{id:int}/archiver")]
    public async Task<ActionResult<Reparation>> Archiver(int id)
    {
        try
        {
            var reparation = await _service.ArchiverAsync(id);
            if (reparation == null)
            {
                return NotFound($"Aucune réparation avec l'identifiant {id}.");
            }
            return Ok(reparation);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
