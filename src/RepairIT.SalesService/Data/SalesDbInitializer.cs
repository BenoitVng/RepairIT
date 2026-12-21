using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using RepairIT.SalesService.Configuration;

namespace RepairIT.SalesService.Data;

// Prépare la base au lancement du service
public class SalesDbInitializer
{
    private readonly SalesDbContext _context;
    private readonly DatabaseOptions _options;
    private readonly ILogger<SalesDbInitializer> _logger;

    public SalesDbInitializer(SalesDbContext context, IOptions<DatabaseOptions> options, ILogger<SalesDbInitializer> logger)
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
        // On ne remet pas les données de démo si des ventes existent déjà
        if (_context.Ventes.Any())
        {
            _logger.LogInformation("La base contient déjà des ventes, aucune donnée ajoutée.");
            return;
        }
        _context.Ventes.AddRange(SalesSeedData.Ventes());
        _context.SaveChanges();
        _logger.LogInformation("Ventes de démonstration créées.");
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
