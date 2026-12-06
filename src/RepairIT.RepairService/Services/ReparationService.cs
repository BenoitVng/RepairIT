using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Enums;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Services;

// Accès à la base pour les réparations et règles de clôture et d'archivage
public class ReparationService : IReparationService
{
    private readonly RepairDbContext _context;
    private readonly ILogger<ReparationService> _logger;

    public ReparationService(RepairDbContext context, ILogger<ReparationService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Les plus récentes en premier, on choisit de voir les réparations en cours ou les archives
    public async Task<List<Reparation>> ListerAsync(bool archivees)
    {
        return await _context.Reparations.AsNoTracking().Where(r => r.EstArchivee == archivees).OrderByDescending(r => r.DateDepot).ToListAsync();
    }

    public async Task<Reparation?> TrouverParIdAsync(int id)
    {
        return await _context.Reparations.FindAsync(id);
    }

    // Renvoie null si le client n'existe pas
    public async Task<Reparation?> EnregistrerAsync(ReparationRequest request)
    {
        if (!await _context.Clients.AnyAsync(c => c.Id == request.ClientId))
        {
            _logger.LogWarning("Enregistrement refusé : client {ClientId} introuvable", request.ClientId);
            return null;
        }
        var reparation = new Reparation
        {
            Type = request.Type,
            Description = request.Description.Trim(),
            ClientId = request.ClientId,
            OrdinateurId = request.OrdinateurId,
            UtilisateurId = request.UtilisateurId,
            Statut = StatutReparation.EnAttente,
            DateDepot = DateTime.UtcNow
        };
        _context.Reparations.Add(reparation);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Réparation {Id} enregistrée pour le client {ClientId}", reparation.Id, reparation.ClientId);
        return reparation;
    }

    // Renvoie null si la réparation n'existe pas, lève une exception si elle est déjà clôturée
    public async Task<Reparation?> CloturerAsync(int id, ClotureRequest request)
    {
        var reparation = await TrouverParIdAsync(id);
        if (reparation == null)
        {
            _logger.LogWarning("Clôture impossible : réparation {Id} introuvable", id);
            return null;
        }
        if (reparation.DateCloture != null)
        {
            throw new InvalidOperationException($"La réparation {id} est déjà clôturée.");
        }
        reparation.Statut = StatutReparation.Termine;
        reparation.Montant = request.Montant;
        reparation.DateCloture = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        _logger.LogInformation("Réparation {Id} clôturée pour un montant de {Montant}", id, request.Montant);
        return reparation;
    }

    // On archive seulement une réparation clôturée, pour ne pas perdre un dossier en cours
    public async Task<Reparation?> ArchiverAsync(int id)
    {
        var reparation = await TrouverParIdAsync(id);
        if (reparation == null)
        {
            _logger.LogWarning("Archivage impossible : réparation {Id} introuvable", id);
            return null;
        }
        if (reparation.DateCloture == null)
        {
            throw new InvalidOperationException($"La réparation {id} doit être clôturée avant d'être archivée.");
        }
        if (reparation.EstArchivee)
        {
            throw new InvalidOperationException($"La réparation {id} est déjà archivée.");
        }
        reparation.EstArchivee = true;
        await _context.SaveChangesAsync();
        _logger.LogInformation("Réparation {Id} archivée", id);
        return reparation;
    }
}
