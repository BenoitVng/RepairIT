namespace RepairIT.UserService.Configuration;

// Paramètres de la base, remplis à partir de appsettings.json
public class DatabaseOptions
{
    public const string Section = "Database";
    // Si vrai, on insère des utilisateurs de démo quand la table est vide
    public bool SeedOnStartup { get; set; } = true;
}
