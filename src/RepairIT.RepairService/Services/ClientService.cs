using System.Text;
using Microsoft.EntityFrameworkCore;
using RepairIT.RepairService.Data;
using RepairIT.Shared.Dtos;
using RepairIT.Shared.Models;

namespace RepairIT.RepairService.Services;

// Accès à la base pour les clients
public class ClientService : IClientService
{
    private readonly RepairDbContext _context;
    private readonly ILogger<ClientService> _logger;

    public ClientService(RepairDbContext context, ILogger<ClientService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // Liste triée par nom puis par prénom
    public async Task<List<Client>> ListerAsync()
    {
        return await _context.Clients.AsNoTracking().OrderBy(c => c.Nom).ThenBy(c => c.Prenom).ToListAsync();
    }

    public async Task<Client?> TrouverParIdAsync(int id)
    {
        return await _context.Clients.FindAsync(id);
    }

    public async Task<Client> AjouterAsync(ClientRequest request)
    {
        var client = new Client();
        AppliquerRequest(client, request);
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Client {Id} ajouté : {Prenom} {Nom}", client.Id, client.Prenom, client.Nom);
        return client;
    }

    // Renvoie null si le client n'existe pas, le contrôleur répond alors 404
    public async Task<Client?> ModifierAsync(int id, ClientRequest request)
    {
        var client = await TrouverParIdAsync(id);
        if (client == null)
        {
            _logger.LogWarning("Modification impossible : client {Id} introuvable", id);
            return null;
        }
        AppliquerRequest(client, request);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Client {Id} modifié", id);
        return client;
    }

    // Fichier CSV avec un point-virgule comme séparateur, ce qui s'ouvre directement dans Excel
    public async Task<string> ExporterCsvAsync()
    {
        var clients = await ListerAsync();
        var csv = new StringBuilder();
        csv.AppendLine("Id;Nom;Prenom;Telephone;Email;AdressePostale");
        foreach (var client in clients)
        {
            csv.AppendLine($"{client.Id};{Nettoyer(client.Nom)};{Nettoyer(client.Prenom)};{Nettoyer(client.Telephone)};{Nettoyer(client.Email)};{Nettoyer(client.AdressePostale)}");
        }
        _logger.LogInformation("Export CSV de {Nombre} clients", clients.Count);
        return csv.ToString();
    }

    // Un point-virgule dans une valeur casserait les colonnes du CSV, on le remplace par une virgule
    private static string Nettoyer(string valeur)
    {
        return valeur.Replace(";", ",");
    }

    // Copie les champs du DTO dans l'entité, utilisé pour l'ajout et la modification
    private static void AppliquerRequest(Client client, ClientRequest request)
    {
        client.Nom = request.Nom.Trim();
        client.Prenom = request.Prenom.Trim();
        client.Telephone = request.Telephone.Trim();
        client.Email = request.Email.Trim().ToLower();
        client.AdressePostale = request.AdressePostale.Trim();
    }
}
