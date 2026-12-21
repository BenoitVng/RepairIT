using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.SalesService.Configuration;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

// Calculs sur les ventes avec LINQ : chiffre d'affaires, top produits et statistiques
public class StatistiqueService : IStatistiqueService
{
    private readonly SalesDbContext _context;
    private readonly TableauDeBordOptions _options;
    private readonly ILogger<StatistiqueService> _logger;

    public StatistiqueService(SalesDbContext context, IOptions<TableauDeBordOptions> options, ILogger<StatistiqueService> logger)
    {
        _context = context;
        _options = options.Value;
        _logger = logger;
    }

    // On regroupe les ventes par mois, du plus ancien au plus récent
    public async Task<List<ChiffreAffairesMois>> CalculerChiffreAffairesAsync()
    {
        return await _context.Ventes
            .GroupBy(v => new { v.DateVente.Year, v.DateVente.Month })
            .OrderBy(g => g.Key.Year)
            .ThenBy(g => g.Key.Month)
            .Select(g => new ChiffreAffairesMois
            {
                Annee = g.Key.Year,
                Mois = g.Key.Month,
                NombreVentes = g.Count(),
                Montant = g.Sum(v => v.Montant)
            })
            .ToListAsync();
    }

    // Les ordinateurs les plus vendus, départagés par le montant en cas d'égalité
    public async Task<List<TopProduit>> CalculerTopProduitsAsync()
    {
        return await _context.Ventes
            .GroupBy(v => v.OrdinateurId)
            .OrderByDescending(g => g.Count())
            .ThenByDescending(g => g.Sum(v => v.Montant))
            .Take(_options.NombreTopProduits)
            .Select(g => new TopProduit
            {
                OrdinateurId = g.Key,
                NombreVentes = g.Count(),
                Montant = g.Sum(v => v.Montant)
            })
            .ToListAsync();
    }

    public async Task<StatistiquesVentes> CalculerStatistiquesAsync()
    {
        // Sans vente, la moyenne, le min et le max n'existent pas : on renvoie des zéros
        if (!await _context.Ventes.AnyAsync())
        {
            return new StatistiquesVentes();
        }
        return new StatistiquesVentes
        {
            NombreVentes = await _context.Ventes.CountAsync(),
            ChiffreAffaires = await _context.Ventes.SumAsync(v => v.Montant),
            MontantMoyen = Math.Round(await _context.Ventes.AverageAsync(v => v.Montant), 2),
            MontantMin = await _context.Ventes.MinAsync(v => v.Montant),
            MontantMax = await _context.Ventes.MaxAsync(v => v.Montant)
        };
    }

    // Rassemble les calculs et les dernières ventes pour le tableau de bord
    public async Task<TableauDeBord> ObtenirTableauDeBordAsync()
    {
        return new TableauDeBord
        {
            Statistiques = await CalculerStatistiquesAsync(),
            ChiffreAffaires = await CalculerChiffreAffairesAsync(),
            TopProduits = await CalculerTopProduitsAsync(),
            DernieresVentes = await ListerDernieresVentesAsync()
        };
    }

    public async Task<string> ExporterChiffreAffairesCsvAsync()
    {
        var mois = await CalculerChiffreAffairesAsync();
        var csv = new StringBuilder();
        csv.AppendLine("Annee;Mois;NombreVentes;Montant");
        foreach (var ligne in mois)
        {
            csv.AppendLine($"{ligne.Annee};{ligne.Mois};{ligne.NombreVentes};{FormaterMontant(ligne.Montant)}");
        }
        _logger.LogInformation("Export CSV du chiffre d'affaires sur {Nombre} mois", mois.Count);
        return csv.ToString();
    }

    public async Task<string> ExporterTopProduitsCsvAsync()
    {
        var produits = await CalculerTopProduitsAsync();
        var csv = new StringBuilder();
        csv.AppendLine("OrdinateurId;NombreVentes;Montant");
        foreach (var produit in produits)
        {
            csv.AppendLine($"{produit.OrdinateurId};{produit.NombreVentes};{FormaterMontant(produit.Montant)}");
        }
        _logger.LogInformation("Export CSV des {Nombre} produits les plus vendus", produits.Count);
        return csv.ToString();
    }

    private async Task<List<Vente>> ListerDernieresVentesAsync()
    {
        return await _context.Ventes.AsNoTracking().OrderByDescending(v => v.DateVente).Take(_options.NombreDernieresVentes).ToListAsync();
    }

    // Virgule décimale pour qu'Excel en français reconnaisse les montants comme des nombres
    private static string FormaterMontant(decimal montant)
    {
        return montant.ToString("F2", CultureInfo.GetCultureInfo("fr-FR"));
    }
}
