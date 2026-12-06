using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.RepairService.Configuration;

namespace RepairIT.RepairService.Data;

// Prépare la base au lancement du service
public class RepairDbInitializer
{
    private readonly RepairDbContext _context;
    private readonly DatabaseOptions _options;
    private readonly ILogger<RepairDbInitializer> _logger;

    public RepairDbInitializer(RepairDbContext context, IOptions<DatabaseOptions> options, ILogger<RepairDbInitializer> logger)
    {
        _context = context;
        _options = options.Value;
        _logger = logger;
    }

    public void Initialiser()
    {
        CreerBase();
        if (!_options.SeedOnStartup)
        {
            _logger.LogInformation("Initialisation des données désactivée par la configuration.");
            return;
        }
        // On ne remet pas les données de démo si des clients existent déjà
        if (_context.Clients.Any())
        {
            _logger.LogInformation("La base contient déjà des clients, aucune donnée ajoutée.");
            return;
        }
        var clients = RepairSeedData.Clients();
        _context.Clients.AddRange(clients);
        _context.SaveChanges();
        // Les clients sont enregistrés avant pour avoir leurs identifiants
        _context.Reparations.AddRange(RepairSeedData.Reparations(clients));
        _context.SaveChanges();
        _logger.LogInformation("Clients et réparations de démonstration créés.");
    }

    // Migrate pour PostgreSQL, EnsureCreated pour la base en mémoire des tests
    private void CreerBase()
    {
        if (_context.Database.IsRelational())
        {
            _context.Database.Migrate();
            return;
        }
        _context.Database.EnsureCreated();
    }
}
