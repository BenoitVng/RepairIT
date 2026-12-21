using Microsoft.EntityFrameworkCore;
using RepairIT.SalesService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.SalesService.Services;

// Accès à la base pour les ventes
public class VenteService : IVenteService
{
    private readonly SalesDbContext _context;
    private readonly ILogger<VenteService> _logger;

    public VenteService(SalesDbContext context, ILogger<VenteService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Historique des ventes, les plus récentes en premier
    public async Task<List<Vente>> ListerAsync()
    {
        return await _context.Ventes.AsNoTracking().OrderByDescending(v => v.DateVente).ToListAsync();
    }

    public async Task<Vente?> TrouverParIdAsync(int id)
    {
        return await _context.Ventes.FindAsync(id);
    }

    public async Task<Vente> EnregistrerAsync(VenteRequest request)
    {
        var vente = new Vente
        {
            Montant = request.Montant,
            ClientId = request.ClientId,
            UtilisateurId = request.UtilisateurId,
            OrdinateurId = request.OrdinateurId,
            DateVente = DateTime.UtcNow
        };
        _context.Ventes.Add(vente);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Vente {Id} enregistrée pour un montant de {Montant}", vente.Id, vente.Montant);
        return vente;
    }
}
