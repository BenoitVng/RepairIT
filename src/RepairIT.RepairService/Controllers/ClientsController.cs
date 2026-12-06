using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.RepairService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Controllers;

// Routes de la gestion des clients, la logique est dans ClientService
[ApiController]
[Route("api/clients")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _service;
    private readonly ILogger<ClientsController> _logger;

    public ClientsController(IClientService service, ILogger<ClientsController> logger)
    {
        _service = service;
        _logger = logger;
    }

    // Renvoie tous les clients
    [HttpGet]
    public async Task<ActionResult<List<Client>>> Lister()
    {
        _logger.LogInformation("Liste des clients demandée");
        return Ok(await _service.ListerAsync());
    }

    // Renvoie un client, ou 404 s'il n'existe pas
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Client>> TrouverParId(int id)
    {
        var client = await _service.TrouverParIdAsync(id);
        if (client == null)
        {
            return NotFound($"Aucun client avec l'identifiant {id}.");
        }
        return Ok(client);
    }

    // Ajoute un client, la validation du DTO renvoie 400 si un champ est faux
    [HttpPost]
    public async Task<ActionResult<Client>> Ajouter([FromBody] ClientRequest request)
    {
        var client = await _service.AjouterAsync(request);
        return CreatedAtAction(nameof(TrouverParId), new { id = client.Id }, client);
    }

    // Modifie un client existant
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Client>> Modifier(int id, [FromBody] ClientRequest request)
    {
        var client = await _service.ModifierAsync(id, request);
        if (client == null)
        {
            return NotFound($"Aucun client avec l'identifiant {id}.");
        }
        return Ok(client);
    }

    // Télécharge la liste des clients au format CSV
    [HttpGet("export")]
    public async Task<IActionResult> Exporter()
    {
        var csv = await _service.ExporterCsvAsync();
        // Le BOM UTF-8 au début du fichier permet à Excel d'afficher correctement les accents
        var contenu = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(contenu, "text/csv", "clients.csv");
    }
}
