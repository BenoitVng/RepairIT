namespace RepairIT.SalesService.Configuration;

// Paramètres de la base, remplis à partir de appsettings.json
public class DatabaseOptions
{
    public const string Section = "Database";
    // Si vrai, on insère des ventes de démo quand la base est vide
    public bool SeedOnStartup { get; set; } = true;
}
