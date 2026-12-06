namespace RepairIT.RepairService.Configuration;

// Paramètres de la base, remplis à partir de appsettings.json
public class DatabaseOptions
{
    public const string Section = "Database";
    // Si vrai, on insère des clients et des réparations de démo quand la base est vide
    public bool SeedOnStartup { get; set; } = true;
}
