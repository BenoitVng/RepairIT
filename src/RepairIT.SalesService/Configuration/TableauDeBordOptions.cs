namespace RepairIT.SalesService.Configuration;

// Paramètres du tableau de bord, remplis à partir de appsettings.json
public class TableauDeBordOptions
{
    public const string Section = "TableauDeBord";
    // Nombre d'ordinateurs dans le classement des meilleures ventes
    public int NombreTopProduits { get; set; } = 5;
    // Nombre de ventes récentes affichées sur le tableau de bord
    public int NombreDernieresVentes { get; set; } = 10;
}
