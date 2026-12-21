using System.Text;
using Microsoft.AspNetCore.Mvc;
using RepairIT.SalesService.Services;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Controllers;

// Routes de la gestion des ventes, la logique est dans VenteService et StatistiqueService
[ApiController]
[Route("api/ventes")]
public class VentesController : ControllerBase
{
    private readonly IVenteService _venteService;
    private readonly IStatistiqueService _statistiqueService;
    private readonly ILogger<VentesController> _logger;

    public VentesController(IVenteService venteService, IStatistiqueService statistiqueService, ILogger<VentesController> logger)
    {
        _venteService = venteService;
        _statistiqueService = statistiqueService;
        _logger = logger;
    }

    // Historique de toutes les ventes
    [HttpGet]
    public async Task<ActionResult<List<Vente>>> Lister()
    {
        _logger.LogInformation("Historique des ventes demandé");
        return Ok(await _venteService.ListerAsync());
    }

    // Renvoie une vente, ou 404 si elle n'existe pas
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Vente>> TrouverParId(int id)
    {
        var vente = await _venteService.TrouverParIdAsync(id);
        if (vente == null)
        {
            return NotFound($"Aucune vente avec l'identifiant {id}.");
        }
        return Ok(vente);
    }

    // Enregistre une vente, la validation du DTO renvoie 400 si un champ est faux
    [HttpPost]
    public async Task<ActionResult<Vente>> Enregistrer([FromBody] VenteRequest request)
    {
        var vente = await _venteService.EnregistrerAsync(request);
        return CreatedAtAction(nameof(TrouverParId), new { id = vente.Id }, vente);
    }

    // Chiffre d'affaires mois par mois
    [HttpGet("chiffre-affaires")]
    public async Task<ActionResult<List<ChiffreAffairesMois>>> ChiffreAffaires()
    {
        return Ok(await _statistiqueService.CalculerChiffreAffairesAsync());
    }

    [HttpGet("chiffre-affaires/export")]
    public async Task<IActionResult> ExporterChiffreAffaires()
    {
        return CreerFichierCsv(await _statistiqueService.ExporterChiffreAffairesCsvAsync(), "chiffre-affaires.csv");
    }

    // Classement des ordinateurs les plus vendus
    [HttpGet("top-produits")]
    public async Task<ActionResult<List<TopProduit>>> TopProduits()
    {
        return Ok(await _statistiqueService.CalculerTopProduitsAsync());
    }

    [HttpGet("top-produits/export")]
    public async Task<IActionResult> ExporterTopProduits()
    {
        return CreerFichierCsv(await _statistiqueService.ExporterTopProduitsCsvAsync(), "top-produits.csv");
    }

    // Nombre de ventes, total, moyenne, minimum et maximum
    [HttpGet("statistiques")]
    public async Task<ActionResult<StatistiquesVentes>> Statistiques()
    {
        return Ok(await _statistiqueService.CalculerStatistiquesAsync());
    }

    // Le BOM UTF-8 au début du fichier permet à Excel de reconnaître l'encodage
    private FileContentResult CreerFichierCsv(string csv, string nomFichier)
    {
        var contenu = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(contenu, "text/csv", nomFichier);
    }
}
