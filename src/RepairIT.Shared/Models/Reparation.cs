using RepairIT.Shared.Enums;

namespace RepairIT.Shared.Models;

// Réparation d'un ordinateur pour un client
public class Reparation
{
    public int Id { get; set; }
    public DateTime DateDepot { get; set; }
    // Reste vide tant que la réparation n'est pas clôturée
    public DateTime? DateCloture { get; set; }
    public TypeReparation Type { get; set; }
    public StatutReparation Statut { get; set; } = StatutReparation.EnAttente;
    public string Description { get; set; } = string.Empty;
    public decimal Montant { get; set; }
    public bool EstArchivee { get; set; }
    public int ClientId { get; set; }
    // L'ordinateur et l'utilisateur sont dans d'autres services, on garde seulement leur identifiant
    public int OrdinateurId { get; set; }
    public int UtilisateurId { get; set; }
}
