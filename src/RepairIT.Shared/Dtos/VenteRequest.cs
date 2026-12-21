using System.ComponentModel.DataAnnotations;

namespace RepairIT.Shared.Dtos;

// Données envoyées pour enregistrer une vente, la date est fixée par le service
public class VenteRequest
{
    [Range(0.01, 100000, ErrorMessage = "Le montant doit être supérieur à 0.")]
    public decimal Montant { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Le client est obligatoire.")]
    public int ClientId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'utilisateur est obligatoire.")]
    public int UtilisateurId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "L'ordinateur est obligatoire.")]
    public int OrdinateurId { get; set; }
}
