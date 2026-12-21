namespace RepairIT.Shared.Models;

// Vente d'un ordinateur à un client
public class Vente
{
    public int Id { get; set; }
    public DateTime DateVente { get; set; }
    public decimal Montant { get; set; }
    // Le client, l'utilisateur et l'ordinateur sont dans d'autres services, on garde seulement leur identifiant
    public int ClientId { get; set; }
    public int UtilisateurId { get; set; }
    public int OrdinateurId { get; set; }
}
